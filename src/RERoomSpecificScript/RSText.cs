using System.Collections.Generic;

namespace ReclaimingEntropy.RERoomSpecificScript;

public class RSText : UpdatableAndDeletable
{
	private class TutorialMessage(string message, int wait, int time)
    {
        public string message { get; } = message;

        public int wait { get; } = wait;

        public int time { get; } = time;
    }

	private bool messageSent;

	private static Dictionary<string, TutorialMessage[]> TutorialMessageDictionary = new()
    {
		{
            "RESB_BEACH2",
			new TutorialMessage[2]
			{
				new("Your children are also your comrades in your expedition.", 40, 400),
				new("They are less clumsy and more capable than other pups, but you can still carry them if you fear they won't be able to keep up.", 40, 400)
			}
		},
		{
            "RESB_BEACH1",
			new TutorialMessage[1]
			{
				new("It is highly recommended to take the upper path in the next room, which continues the tutorial.", 50, 400)
			}
		},
		{
            "RESB_TUTORIAL1",
			new TutorialMessage[2]
			{
				new("Click on your young or their food indicator to select them. Then press the jump button to direct them to the location of the cursor.", 30, 400),
				new("They will stay at that location even if you move to a different room, and defend their position to the best of their ability.", 40, 400)
			}
		},
		{
            "RESB_TUTORIAL2",
			new TutorialMessage[2]
			{
				new("To direct one of your young to follow you or to cancel an order, click on them (or their food indicator) and double-tap either jump, throw, or grab.", 40, 400),
				new("Pressing the map and jump button at once will also recall your entire family, should you have multiple children staying at different points.", 40, 400)
			}
		},
		{
            "RESB_TUTORIAL3",
			new TutorialMessage[5]
			{
				new("You can also press the throw button after selecting a pup to attack any creature at the location of the cursor.", 40, 400),
				new("They will pursue the target and attempt to kill them to the best of their ability.", 40, 350),
				new("However, the strength of your family is in numbers.", 40, 350),
				new("Press the map and throw button at once and all of your children will attack the creature at the location of your cursor.", 40, 400),
				new("Recalling or cancelling attack orders works the same as how movement orders work.", 40, 350)
			}
		},
		{
            "RESB_TUTORIAL4",
			new TutorialMessage[3]
			{
				new("Select a pup and press the grab button to direct them to retrieve the item at the location of your cursor. They will then bring that item back to you.", 40, 400),
				new("If you double-pressed grab instead, and the object at the location of your cursor was edible, they would eat it as soon as they reached its location.", 40, 400),
				new("Your pups will also grab and consume any food they directly encounter when following you or being carried, but this option can be toggled off in remix settings.", 40, 400)
			}
		}
	};

	public RSText(Room room)
	{
		base.room = room;
		messageSent = false;
	}

	public override void Update(bool eu)
	{
		base.Update(eu);
		Player firstRealizedPlayer = room.game.FirstRealizedPlayer;
		if (firstRealizedPlayer != null && room.game.cameras[0].hud != null && firstRealizedPlayer.room == room && room.game.cameras[0].hud.textPrompt.messages.Count < 1 && TutorialMessageDictionary.ContainsKey(room.abstractRoom.name) && !messageSent)
		{
			messageSent = true;
			TutorialMessage[] array = TutorialMessageDictionary[room.abstractRoom.name];
			foreach (TutorialMessage tutorialMessage in array)
			{
				room.game.cameras[0].hud.textPrompt.AddMessage(room.game.rainWorld.inGameTranslator.Translate(tutorialMessage.message), tutorialMessage.wait, tutorialMessage.time, darken: false, hideHud: true);
			}
		}
	}
}
