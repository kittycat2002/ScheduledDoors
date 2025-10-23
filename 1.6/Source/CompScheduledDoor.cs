using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using RimWorld;
using Verse;

namespace ScheduledDoors;

public class CompScheduledDoor : ThingComp
{
	public CompProperties_ScheduledDoor Props => (CompProperties_ScheduledDoor)props;

	public override void ReceiveCompSignal(string signal)
	{
		Building_Door door = parent as Building_Door ?? throw new InvalidOperationException();
		switch (signal)
		{
			case "HoldOpenOn":
			{
				door.holdOpenInt = true;
				break;
			}
			case "HoldOpenOff":
			{
				door.holdOpenInt = false;
				break;
			}
			case "ForbiddenOn":
			{
				if (door.TryGetComp(out CompForbiddable comp))
				{
					comp.Forbidden = true;
				}

				break;
			}
			case "ForbiddenOff":
			{
				if (door.TryGetComp(out CompForbiddable comp))
				{
					comp.Forbidden = false;
				}

				break;
			}
		}
	}
}

[PublicAPI]
public class CompProperties_ScheduledDoor : CompProperties
{
	public CompProperties_ScheduledDoor()
	{
		compClass = typeof(CompScheduledDoor);
	}
	public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
	{
		foreach (string text in base.ConfigErrors(parentDef))
		{
			yield return text;
		}

		if (!typeof(Building_Door).IsAssignableFrom(parentDef.thingClass))
		{
			yield return
				$"A ScheduledDoor comp can only be attached to a building with a class of Building_Door, found {parentDef.thingClass}";
		}
	}
}