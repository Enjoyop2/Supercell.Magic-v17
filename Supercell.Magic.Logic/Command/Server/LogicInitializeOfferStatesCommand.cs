namespace Supercell.Magic.Logic.Command.Server
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public class LogicInitializeOfferStatesCommand : LogicServerCommand
    {
        private readonly SortedDictionary<int, int> m_offerStates = new SortedDictionary<int, int>();

        public override void Destruct()
        {
            base.Destruct();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            for (int i = stream.ReadInt(); i > 0; i--)
            {
                int offerUid = stream.ReadInt();
                this.m_offerStates[offerUid] = stream.ReadInt();
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_offerStates.Count);

            foreach (KeyValuePair<int, int> offerState in this.m_offerStates)
            {
                encoder.WriteInt(offerState.Key);
                encoder.WriteInt(offerState.Value);
            }
        }

        public override int Execute(LogicLevel level)
        {
            LogicOfferManager offerManager = level.GetOfferManager();
            LogicArrayList<LogicOffer> offers = offerManager.GetOffers();

            offerManager.SetEnabled(true);

            for (int i = 0; offers != null && i < offers.Size(); i++)
            {
                if (offers[i] != null && this.m_offerStates.TryGetValue(offers[i].GetUid(), out int state))
                {
                    offers[i].SetState(state);
                }
            }

            if (offers != null)
                offerManager.RefreshStatus();
            level.GetGameListener().OfferStatesInitialized();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.INITIALIZE_OFFER_STATES;
        }

        public void SetOfferState(int offerUid, int state)
        {
            this.m_offerStates[offerUid] = state;
        }
    }
}
