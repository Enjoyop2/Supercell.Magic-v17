namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using System;
    using System.Security.Cryptography;
    using System.Text;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.DataStream;

    // Only Home has the current calendar, eligibility and player-specific deliverables.
    public sealed class BillingOffer
    {
        public int Uid { get; init; }
        public int State { get; init; }
        public int Expires { get; init; }
        public bool Scid { get; init; }
        public string ClaimProduct { get; init; }
        public string ClaimId { get; init; }
        public LogicBillingPackageData Package { get; init; }
        public LogicDeliverableBundle Bundle { get; init; }

        public static string TransactionId(string token) => string.IsNullOrWhiteSpace(token) ? null :
            "scid-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        internal void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.Uid);
            stream.WriteVInt(this.State);
            stream.WriteVInt(this.Expires);
            stream.WriteBoolean(this.Scid);
            stream.WriteString(this.ClaimProduct);
            stream.WriteString(this.ClaimId);
            stream.WriteVInt(this.Package.GetGlobalID());
            this.Bundle.Encode(stream);
        }

        internal static BillingOffer Read(ByteStream stream)
        {
            var offer = new BillingOffer
            {
                Uid = stream.ReadVInt(),
                State = stream.ReadVInt(),
                Expires = stream.ReadVInt(),
                Scid = stream.ReadBoolean(),
                ClaimProduct = stream.ReadString(1024),
                ClaimId = stream.ReadString(128),
                Package = (LogicBillingPackageData)LogicDataTables.GetDataById(stream.ReadVInt(), LogicDataType.BILLING_PACKAGE),
                Bundle = new LogicDeliverableBundle()
            };
            offer.Bundle.Decode(stream);
            return offer;
        }
    }
}
