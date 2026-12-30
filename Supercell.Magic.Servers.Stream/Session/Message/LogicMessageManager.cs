using System;
using System.Runtime.CompilerServices;

using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Command.Server;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Message.Alliance;
using Supercell.Magic.Logic.Message.Alliance.Capital;
using Supercell.Magic.Logic.Message.Alliance.Stream;
using Supercell.Magic.Logic.Message.Avatar.Stream;
using Supercell.Magic.Logic.Message.Home;
using Supercell.Magic.Servers.Core.Network;
using Supercell.Magic.Servers.Core.Network.Message;
using Supercell.Magic.Servers.Core.Network.Message.Account;
using Supercell.Magic.Servers.Core.Network.Message.Request;
using Supercell.Magic.Servers.Core.Network.Message.Session;
using Supercell.Magic.Servers.Core.Network.Request;
using Supercell.Magic.Servers.Core.Util;
using Supercell.Magic.Servers.Stream.Logic;
using Supercell.Magic.Servers.Stream.Session;
using Supercell.Magic.Servers.Stream.Util;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Servers.Stream.Session.Message
{
	public class LogicMessageManager
	{
		private readonly AllianceSession m_session;
		private readonly FriendlyChallenges m_challenges;
		private DateTime m_previousAllianceChatMessageTime;

		public LogicMessageManager(AllianceSession session)
		{
			m_session = session;
			m_challenges = new FriendlyChallenges(session);
		}

		public void ReceiveMessage(PiranhaMessage message)
		{
			switch (message.GetMessageType())
			{
				case SaveAllianceNoticeMessage.MESSAGE_TYPE:
					ClanNotices.Save(m_session, (SaveAllianceNoticeMessage)message);
					break;
				case UnpublishAllianceNoticeMessage.MESSAGE_TYPE:
					ClanNotices.Unpublish(m_session);
					break;
				case AskForAllianceGamesDataMessage.MESSAGE_TYPE:
				case AskForAllianceGamesScoreMessage.MESSAGE_TYPE:
				case AskForAllianceGamesResultsMessage.MESSAGE_TYPE:
					ClanGames.Request(m_session, message);
					break;
				case SaveCapitalArmyMessage.MESSAGE_TYPE:
				case PrioritizeAllianceCapitalUpgradeMessage.MESSAGE_TYPE:
				case CapitalRaidSignupMessage.MESSAGE_TYPE:
				case CapitalRaidAttackDistrictMessage.MESSAGE_TYPE:
				case CapitalRaidVisitMessage.MESSAGE_TYPE:
				case AllianceDistrictBattleReplayMessage.MESSAGE_TYPE:
				case StartAllianceDistrictChallengeMessage.MESSAGE_TYPE:
					if (m_session.Alliance != null && m_session.Alliance.Members.ContainsKey(m_session.AccountId))
						Core.Capital.CapitalRouting.Forward(m_session, message);
					break;
				case LeaveAllianceMessage.MESSAGE_TYPE:
					OnLeaveAllianceMessageReceived((LeaveAllianceMessage)message);
					break;
				case ChatToAllianceStreamMessage.MESSAGE_TYPE:
					OnChatToAllianceStreamMessageReceived((ChatToAllianceStreamMessage)message);
					break;
				case ReactToAllianceStreamEntryMessage.MESSAGE_TYPE:
					ChatReactions.Set(m_session, (ReactToAllianceStreamEntryMessage)message);
					break;
				case RemoveReactionToAllianceStreamEntryMessage.MESSAGE_TYPE:
					ChatReactions.Remove(m_session, (RemoveReactionToAllianceStreamEntryMessage)message);
					break;
				case ChangeAllianceSettingsMessage.MESSAGE_TYPE:
					OnChangeAllianceSettingsMessageReceived((ChangeAllianceSettingsMessage)message);
					break;
				case ChangeAllianceMemberRoleMessage.MESSAGE_TYPE:
					OnChangeAllianceMemberRoleMessageReceived((ChangeAllianceMemberRoleMessage)message);
					break;
				case DonateAllianceUnitMessage.MESSAGE_TYPE:
					OnDonateAllianceUnitMessageReceived((DonateAllianceUnitMessage)message);
					break;
				case RemoveAllianceDonateStreamEntryMessage.MESSAGE_TYPE:
					OnRemoveAllianceDonateStreamEntryMessageReceived((RemoveAllianceDonateStreamEntryMessage)message);
					break;
				case CancelChallengeMessage.MESSAGE_TYPE:
					OnCancelChallengeMessageReceived((CancelChallengeMessage)message);
					break;
				case StartFriendlyScoutMessage.MESSAGE_TYPE:
					m_challenges.Scout((StartFriendlyScoutMessage)message);
					break;
				case AcceptChallengeMessage.MESSAGE_TYPE:
					m_challenges.Accept((AcceptChallengeMessage)message);
					break;
				case UseChallengeCodeMessage.MESSAGE_TYPE:
					m_challenges.Accept((UseChallengeCodeMessage)message);
					break;
				case StartFriendlySpectateMessage.MESSAGE_TYPE:
					m_challenges.Watch((StartFriendlySpectateMessage)message);
					break;
				case StartFriendlyChallengeSpectateMessage.MESSAGE_TYPE:
					m_challenges.Watch((StartFriendlyChallengeSpectateMessage)message);
					break;
				case AllianceStartMemberLiveSpectateMessage.MESSAGE_TYPE:
					m_challenges.Watch((AllianceStartMemberLiveSpectateMessage)message);
					break;
				case RespondToAllianceJoinRequestMessage.MESSAGE_TYPE:
					OnRespondToAllianceJoinRequestMessageReceived((RespondToAllianceJoinRequestMessage)message);
					break;
				case SendAllianceInvitationMessage.MESSAGE_TYPE:
					OnSendAllianceInvitationMessageReceived((SendAllianceInvitationMessage)message);
					break;
				default:
					PiranhaMessage reply = WarChatBridge.Handle(m_session.Alliance, m_session.AccountId, message);
					if (reply != null)
						m_session.SendPiranhaMessage(reply, 1);
					break;
			}
		}

		private void OnLeaveAllianceMessageReceived(LeaveAllianceMessage message)
		{
			if (m_session.Alliance != null)
			{
				Alliance alliance = m_session.Alliance;
				AllianceMemberEntry memberEntry = alliance.Members[m_session.AccountId];

				alliance.RemoveMember(memberEntry, AllianceEventStreamEntryType.LEFT, memberEntry);
				AllianceManager.Save(alliance);
			}
		}

		public void OnChatToAllianceStreamMessageReceived(ChatToAllianceStreamMessage message)
		{
			if (!CanSendGlobalChatMessage())
				return;

			if (m_session.Alliance != null)
			{
				string chatMessage = message.RemoveMessage();

				if (string.IsNullOrEmpty(chatMessage))
					return;
				if (chatMessage.Length > 128)
					chatMessage = chatMessage.Substring(0, 128);

				AllianceMemberEntry memberEntry = m_session.Alliance.Members[m_session.AccountId];
				ChatStreamEntry chatStreamEntry = new ChatStreamEntry();
				AllianceStreamEntryUtil.SetSenderInfo(chatStreamEntry, memberEntry);

				chatStreamEntry.SetMessage(WordCensorUtil.FilterMessage(chatMessage));
				chatStreamEntry.SetValue88(message.RemoveChatTags());

				bool isLeader = memberEntry.GetRole() == LogicAvatarAllianceRole.LEADER || memberEntry.GetRole() == LogicAvatarAllianceRole.CO_LEADER;

				if (message.IsPinned() && isLeader && m_session.Alliance.CanPinStreamEntry())
					chatStreamEntry.SetPinState(Alliance.PIN_STATE_PINNED);

				StreamManager.Create(m_session.Alliance.Id, chatStreamEntry);
				m_session.Alliance.AddStreamEntry(chatStreamEntry);
				AllianceManager.Save(m_session.Alliance);
			}
		}

		private void OnChangeAllianceSettingsMessageReceived(ChangeAllianceSettingsMessage message)
		{
			if (m_session.Alliance != null)
			{
				AllianceMemberEntry memberEntry = m_session.Alliance.Members[m_session.AccountId];

				if (memberEntry.GetRole() != LogicAvatarAllianceRole.LEADER && memberEntry.GetRole() != LogicAvatarAllianceRole.CO_LEADER)
					return;

				m_session.Alliance.SetAllianceSettings(message.GetAllianceDescription(), (AllianceType)message.GetAllianceType(), message.GetAllianceBadgeData(), message.GetRequiredScore(),
															message.GetRequiredDuelScore(), message.GetRequiredTownHallLevel(), message.GetWarFrequency(), message.GetRegion(), message.GetChatLocale(),
															message.GetPublishWarLog(), message.GetAllowArrangedWarRequests(), message.GetFamilyFriendly(), message.GetTagList());

				m_session.Alliance.AddEvent(memberEntry, AllianceEventStreamEntryType.CHANGED_SETTINGS, memberEntry);
				AllianceManager.Save(m_session.Alliance);
			}
		}

		private void OnChangeAllianceMemberRoleMessageReceived(ChangeAllianceMemberRoleMessage message)
		{
			if (m_session.Alliance != null)
			{
				LogicLong memberId = message.RemoveMemberAvatarId();

				if (!m_session.Alliance.Members.TryGetValue(memberId, out AllianceMemberEntry memberEntry))
					return;

				AllianceMemberEntry eventMemberEntry = m_session.Alliance.Members[m_session.AccountId];

				if (message.GetNewRole() == LogicAvatarAllianceRole.MEMBER ||
					message.GetNewRole() == LogicAvatarAllianceRole.LEADER ||
					message.GetNewRole() == LogicAvatarAllianceRole.ELDER ||
					message.GetNewRole() == LogicAvatarAllianceRole.CO_LEADER)
				{
					if (memberEntry.HasLowerRoleThan(eventMemberEntry.GetRole()) &&
						!eventMemberEntry.HasLowerRoleThan(message.GetNewRole()))
					{
						if (message.GetNewRole() == LogicAvatarAllianceRole.LEADER)
							m_session.Alliance.ChangeMemberRole(eventMemberEntry, LogicAvatarAllianceRole.CO_LEADER, eventMemberEntry);
						m_session.Alliance.ChangeMemberRole(memberEntry, message.GetNewRole(), eventMemberEntry);

						AllianceManager.Save(m_session.Alliance);
					}
				}
			}
		}

		private void OnDonateAllianceUnitMessageReceived(DonateAllianceUnitMessage message)
		{
			if (m_session.Alliance != null)
			{
				Alliance alliance = m_session.Alliance;
				LogicCombatItemData unitData = message.GetAllianceUnitCharacterData();

				// LogicDonateAllianceUnitCommand::execute refuses the other units without an answer, which would keep their space in the request taken.
				if (unitData.GetVillageType() == 0 && unitData.CanBeDonated())
				{
					// The season pass and the calendar lower the price to a gem at the least. The home of the player knows the price and takes a donation back that it cannot pay.
					// With army loadouts that price is elixir, so a unit does not have to be in the army.
					if (message.GetQuickDonate() && (!LogicDataTables.GetGlobals().EnableQuickDonate() || m_session.LogicClientAvatar.GetDiamonds() <= 0))
						return;

					if (alliance.StreamEntryList.IndexOf(message.GetStreamId()) != -1)
					{
						StreamEntry streamEntry = StreamManager.GetAllianceStream(message.GetStreamId());

						if (streamEntry.GetStreamEntryType() == StreamEntryType.DONATE)
						{
							DonateStreamEntry donateStreamEntry = (DonateStreamEntry)streamEntry;

							if (donateStreamEntry.CanAddDonation(m_session.AccountId, unitData, alliance.Header.GetExpLevel(),
																 m_session.LogicClientAvatar.GetUnitUpgradeLevel(unitData)))
							{
								donateStreamEntry.AddDonation(m_session.AccountId, unitData, m_session.LogicClientAvatar.GetUnitUpgradeLevel(unitData));
								donateStreamEntry.SetDonationPendingRequestCount(donateStreamEntry.GetDonationPendingRequestCount() + 1);

								StreamManager.Save(donateStreamEntry);

								alliance.UpdateStreamEntry(donateStreamEntry);

								LogicDonateAllianceUnitCommand logicDonateAllianceUnitCommand = new LogicDonateAllianceUnitCommand();
								logicDonateAllianceUnitCommand.SetData(unitData, streamEntry.GetId(), message.GetQuickDonate());
								ServerMessageManager.SendMessage(new GameAllowServerCommandMessage
								{
									AccountId = m_session.AccountId,
									ServerCommand = logicDonateAllianceUnitCommand
								}, 9);
							}
						}
					}
				}
			}
		}

		// This client request has a native setter only.
		[UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_streamEntryId")]
		private static extern ref LogicLong EntryId(RemoveAllianceDonateStreamEntryMessage message);

		private void OnRemoveAllianceDonateStreamEntryMessageReceived(RemoveAllianceDonateStreamEntryMessage message)
		{
			Alliance alliance = m_session.Alliance;
			LogicLong id = EntryId(message);

			if (id == null || alliance == null || alliance.StreamEntryList.IndexOf(id) == -1)
				return;

			if (StreamManager.GetAllianceStream(id) is DonateStreamEntry request && request.GetSenderAvatarId().Equals(m_session.AccountId))
			{
				alliance.RemoveStreamEntry(id);
				AllianceManager.Save(alliance);
			}
		}

		private void OnCancelChallengeMessageReceived(CancelChallengeMessage message)
		{
			if (m_session.Alliance != null)
			{
				Alliance alliance = m_session.Alliance;
				AllianceMemberEntry memberEntry = alliance.Members[m_session.AccountId];

				for (int i = 0; i < alliance.StreamEntryList.Size(); i++)
				{
					StreamEntry streamEntry = StreamManager.GetAllianceStream(alliance.StreamEntryList[i]);

					if (streamEntry is ChallengeStreamEntry or BuilderBaseChallengeStreamEntry && streamEntry.GetSenderAvatarId().Equals(memberEntry.GetAvatarId()) &&
						(message.GetChallengeId() == null || message.GetChallengeId().Equals(streamEntry.GetId())))
					{
						if (ChallengeReservations.IsClosed(streamEntry))
							return;

						alliance.RemoveStreamEntry(streamEntry.GetId());
						AllianceManager.Save(alliance);
						return;
					}
				}
			}
		}

		private void OnRespondToAllianceJoinRequestMessageReceived(RespondToAllianceJoinRequestMessage message)
		{
			if (m_session.Alliance != null)
			{
				Alliance alliance = m_session.Alliance;
				AllianceMemberEntry memberEntry = alliance.Members[m_session.AccountId];

				if (memberEntry.GetRole() == LogicAvatarAllianceRole.MEMBER)
				{
					SendInvitationFailed(AllianceInvitationFailure.NO_RIGHTS);
					return;
				}

				LogicLong streamId = message.GetStreamId();

				if (alliance.StreamEntryList.IndexOf(streamId) != -1)
				{
					StreamEntry streamEntry = StreamManager.GetAllianceStream(message.GetStreamId());

					if (streamEntry.GetStreamEntryType() == StreamEntryType.JOIN_REQUEST)
					{
						JoinRequestAllianceStreamEntry joinRequestAllianceStreamEntry = (JoinRequestAllianceStreamEntry)streamEntry;

						if (joinRequestAllianceStreamEntry.GetState() == 1)
						{
							if (message.IsAccepted())
							{
								ServerRequestManager.Create(new GameJoinAllianceRequestMessage
								{
									AccountId = joinRequestAllianceStreamEntry.GetSenderAvatarId(),
									AllianceId = alliance.Id,
									Invited = true
								}, ServerManager.GetDocumentSocket(9, joinRequestAllianceStreamEntry.GetSenderAvatarId())).OnComplete = args =>
								{
									if (m_session.IsDestructed())
										return;

									if (args.ErrorCode == ServerRequestError.Success)
									{
										if (args.ResponseMessage.Success)
										{
											joinRequestAllianceStreamEntry.SetState(2);
											joinRequestAllianceStreamEntry.SetResponderName(memberEntry.GetName());
											alliance.UpdateStreamEntry(joinRequestAllianceStreamEntry);

											StreamManager.Save(joinRequestAllianceStreamEntry);
										}
										else
										{
											GameJoinAllianceResponseMessage gameJoinAllianceResponseMessage = (GameJoinAllianceResponseMessage)args.ResponseMessage;
											AllianceInvitationFailure failure = AllianceInvitationFailure.GENERIC;

											switch (gameJoinAllianceResponseMessage.ErrorReason)
											{
												case GameJoinAllianceResponseMessage.Reason.NO_CASTLE:
													failure = AllianceInvitationFailure.NO_CASTLE;

													if (joinRequestAllianceStreamEntry.GetState() == 1)
													{
														alliance.RemoveStreamEntry(joinRequestAllianceStreamEntry.GetId());
														AllianceManager.Save(alliance);
													}

													break;
												case GameJoinAllianceResponseMessage.Reason.ALREADY_IN_ALLIANCE:
													failure = AllianceInvitationFailure.ALREADY_IN_ALLIANCE;

													if (joinRequestAllianceStreamEntry.GetState() == 1)
													{
														alliance.RemoveStreamEntry(joinRequestAllianceStreamEntry.GetId());
														AllianceManager.Save(alliance);
													}

													break;
											}

											SendInvitationFailed(failure);
										}
									}
									else
									{
										SendInvitationFailed(AllianceInvitationFailure.GENERIC);
									}
								};
							}
							else
							{
								joinRequestAllianceStreamEntry.SetState(0);
								joinRequestAllianceStreamEntry.SetResponderName(memberEntry.GetName());
								alliance.UpdateStreamEntry(joinRequestAllianceStreamEntry);

								StreamManager.Save(joinRequestAllianceStreamEntry);

								JoinAllianceResponseAvatarStreamEntry joinAllianceResponseAvatarStreamEntry = new JoinAllianceResponseAvatarStreamEntry();

								joinAllianceResponseAvatarStreamEntry.SetSenderAvatarId(memberEntry.GetAvatarId());
								joinAllianceResponseAvatarStreamEntry.SetSenderHomeId(memberEntry.GetHomeId());
								joinAllianceResponseAvatarStreamEntry.SetSenderName(memberEntry.GetName());
								joinAllianceResponseAvatarStreamEntry.SetSenderLevel(memberEntry.GetExpLevel());
								joinAllianceResponseAvatarStreamEntry.SetSenderLeagueType(memberEntry.GetLeagueType());

								joinAllianceResponseAvatarStreamEntry.SetAllianceId(alliance.Id);
								joinAllianceResponseAvatarStreamEntry.SetAllianceName(alliance.Header.GetAllianceName());
								joinAllianceResponseAvatarStreamEntry.SetAllianceBadgeData(alliance.Header.GetAllianceBadgeInfo());

								ServerMessageManager.SendMessage(new CreateAvatarStreamMessage
								{
									AccountId = joinRequestAllianceStreamEntry.GetSenderAvatarId(),
									Entry = joinAllianceResponseAvatarStreamEntry
								}, 9);
							}
						}
					}
				}
			}
		}

		private void OnSendAllianceInvitationMessageReceived(SendAllianceInvitationMessage message)
		{
			if (m_session.Alliance != null)
			{
				Alliance alliance = m_session.Alliance;
				AllianceMemberEntry memberEntry = alliance.Members[m_session.AccountId];

				if (memberEntry.GetRole() == LogicAvatarAllianceRole.MEMBER)
				{
					SendInvitationFailed(AllianceInvitationFailure.NO_RIGHTS);
					return;
				}

				AllianceInvitationAvatarStreamEntry allianceInvitationAvatarStreamEntry = new AllianceInvitationAvatarStreamEntry();

				allianceInvitationAvatarStreamEntry.SetSenderAvatarId(memberEntry.GetAvatarId());
				allianceInvitationAvatarStreamEntry.SetSenderHomeId(memberEntry.GetHomeId());
				allianceInvitationAvatarStreamEntry.SetSenderName(memberEntry.GetName());
				allianceInvitationAvatarStreamEntry.SetSenderLevel(memberEntry.GetExpLevel());
				allianceInvitationAvatarStreamEntry.SetSenderLeagueType(memberEntry.GetLeagueType());

				allianceInvitationAvatarStreamEntry.SetAllianceId(alliance.Id);
				allianceInvitationAvatarStreamEntry.SetAllianceName(alliance.Header.GetAllianceName());
				allianceInvitationAvatarStreamEntry.SetAllianceBadgeData(alliance.Header.GetAllianceBadgeInfo());
				allianceInvitationAvatarStreamEntry.SetAllianceExpLevel(alliance.Header.GetExpLevel());

				// The client hides an invitation without this flag from a player who is already in a clan.
				allianceInvitationAvatarStreamEntry.SetFriendRequest(true);

				ServerRequestManager.Create(new GameCreateAllianceInvitationRequestMessage
				{
					AccountId = message.GetAvatarId(),
					Entry = allianceInvitationAvatarStreamEntry
				}, ServerManager.GetDocumentSocket(9, message.GetAvatarId())).OnComplete = args =>
				{
					if (m_session.IsDestructed())
						return;

					if (args.ErrorCode == ServerRequestError.Success)
					{
						GameCreateAllianceInvitationResponseMessage responseMessage = (GameCreateAllianceInvitationResponseMessage)args.ResponseMessage;

						if (responseMessage.Success)
						{
							m_session.SendPiranhaMessage(new AllianceInvitationSentOkMessage(), 1);
						}
						else
						{
							AllianceInvitationFailure failure = AllianceInvitationFailure.GENERIC;

							switch (responseMessage.ErrorReason)
							{
								case GameCreateAllianceInvitationResponseMessage.Reason.NO_CASTLE:
									failure = AllianceInvitationFailure.NO_CASTLE;
									break;
								case GameCreateAllianceInvitationResponseMessage.Reason.ALREADY_IN_ALLIANCE:
									failure = AllianceInvitationFailure.ALREADY_IN_ALLIANCE;
									break;
								case GameCreateAllianceInvitationResponseMessage.Reason.ALREADY_HAS_AN_INVITE:
									failure = AllianceInvitationFailure.ALREADY_HAS_AN_INVITE;
									break;
								case GameCreateAllianceInvitationResponseMessage.Reason.HAS_TOO_MANY_INVITES:
									failure = AllianceInvitationFailure.HAS_TOO_MANY_INVITES;
									break;
							}

							SendInvitationFailed(failure);
						}
					}
					else
					{
						SendInvitationFailed(AllianceInvitationFailure.GENERIC);
					}
				};
			}
		}

		private void SendInvitationFailed(AllianceInvitationFailure failure)
		{
			AllianceInvitationSendFailedMessage allianceInvitationSendFailedMessage = new AllianceInvitationSendFailedMessage();
			allianceInvitationSendFailedMessage.SetReason((AllianceInvitationSendFailedMessage.Reason)failure); // its names stand one number too low
			m_session.SendPiranhaMessage(allianceInvitationSendFailedMessage, 1);
		}

		private bool CanSendGlobalChatMessage()
		{
			return DateTime.UtcNow.Subtract(m_previousAllianceChatMessageTime).TotalSeconds >= 1d;
		}
	}
}