namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Titan.Message;

    public sealed class DevicePerformanceMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10337;

        private LogicArrayList<DevicePerformanceMeasurement> m_measurements;

        public DevicePerformanceMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public override void Decode()
        {
            base.Decode();
            this.m_measurements = null;
            if (this.m_stream.ReadBoolean())
            {
                this.m_measurements = new LogicArrayList<DevicePerformanceMeasurement>();
                for (int count = this.m_stream.ReadVInt(); count > 0; count--)
                {
                    DevicePerformanceMeasurement entry = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        entry = new DevicePerformanceMeasurement();
                        entry.Decode(this.m_stream);
                    }
                    this.m_measurements.Add(entry);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_measurements != null);
            if (this.m_measurements != null)
            {
                this.m_stream.WriteVInt(this.m_measurements.Size());
                for (int i = 0; i < this.m_measurements.Size(); i++)
                {
                    DevicePerformanceMeasurement entry = this.m_measurements[i];
                    this.m_stream.WriteBoolean(entry != null);
                    entry?.Encode(this.m_stream);
                }
            }
        }

        public LogicArrayList<DevicePerformanceMeasurement> GetMeasurements() => this.m_measurements;
        public void SetMeasurements(LogicArrayList<DevicePerformanceMeasurement> value) => this.m_measurements = value;
    }
}
