namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicSkinCameraDataTable : LogicDataTable
    {
        public LogicSkinCameraDataTable(CSVNode node) : base(node.GetTable(), LogicDataType.SKIN_CAMERA)
        {
            this.SetName("skin_cameras");
        }
    }
}
