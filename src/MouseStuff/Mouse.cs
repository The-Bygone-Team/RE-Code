using UnityEngine;

namespace ReclaimingEntropy.MouseStuff;

public class Mouse : UpdatableAndDeletable
{
	public class MouseOrder
	{
		public class MouseOrderTypes
		{
			public string name = "default";

			public int importance = 0;

			public MouseOrderTypes(string name, int importance)
			{
				this.name = name;
				this.importance = importance;
			}
		}

		public static readonly MouseOrderTypes Clicked = new("Clicked", 0);

		public static readonly MouseOrderTypes Retrieve = new("Retrieve", 5);

		public static readonly MouseOrderTypes Kill = new("Kill", 9);

		public static readonly MouseOrderTypes Protect = new("Protect", 3);

		public MouseOrderTypes type;

		public Vector2 pos;

		public AbstractPhysicalObject obj;

		public MouseOrder(string type, int importance, Vector2 pos, AbstractPhysicalObject obj = null)
		{
			this.type = new MouseOrderTypes(type, importance);
			this.pos = pos;
			this.obj = obj;
		}
	}

	public Vector2 mousePos;

	public bool mouseDown;

	public bool mouseClick;

	public bool lastMouseDown;

	public PupClickableHandler owner;

	public Mouse(PupClickableHandler owner)
	{
		this.owner = owner;
		this.owner.room.AddObject(this);
	}

	public override void Update(bool eu)
	{
		base.Update(eu);
		mousePos = new Vector2(Futile.mousePosition.x, Futile.mousePosition.y) + owner.room.game.cameras[0].pos;
		mouseDown = Input.GetMouseButton(0);
		mouseClick = mouseDown && !lastMouseDown;
		lastMouseDown = mouseDown;
		if (mouseClick)
		{
			owner.Clicked(mousePos);
		}
	}
}
