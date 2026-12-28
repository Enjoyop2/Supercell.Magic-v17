namespace Supercell.Magic.Servers.Admin
{
    using System;
    using System.Net;
    using System.Net.Sockets;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;

    public sealed class LanOnlyMiddleware(RequestDelegate next)
    {
        public Task InvokeAsync(HttpContext context)
        {
            // Only the transport peer is authoritative. Do not enable ForwardedHeaders ahead of this gate.
            if (!IsLocal(context.Connection.RemoteIpAddress))
                return Deny(context, "Admin access is limited to the local network.");

            var request = context.Request;
            if (request.Headers.TryGetValue("Origin", out var origin) &&
                !string.Equals(origin, $"{request.Scheme}://{request.Host}", StringComparison.OrdinalIgnoreCase))
                return Deny(context, "Use the admin interface from this origin.");

            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.Headers["Content-Security-Policy"] = "default-src 'self'; frame-ancestors 'none'; base-uri 'none'; form-action 'self'";
            return next(context);
        }

        private static Task Deny(HttpContext context, string error)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return context.Response.WriteAsJsonAsync(new { error });
        }

        private static bool IsLocal(IPAddress address)
        {
            if (address == null) return false;
            if (address.IsIPv4MappedToIPv6) address = address.MapToIPv4();
            if (IPAddress.IsLoopback(address)) return true;

            var bytes = address.GetAddressBytes();
            if (address.AddressFamily == AddressFamily.InterNetworkV6)
                return address.IsIPv6LinkLocal || (bytes[0] & 0xfe) == 0xfc;

            return bytes[0] == 10 || bytes[0] == 172 && bytes[1] is >= 16 and <= 31 ||
                   bytes[0] == 192 && bytes[1] == 168;
        }
    }
}
