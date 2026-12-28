using Godot;
using System;

public partial class SpravksMenuBar : PopupMenu {
	AcceptDialog AboutProg;
	AcceptDialog YslovHelp;
	AcceptDialog SimHelp;
	AcceptDialog GrafHelp;

	TabContainer tabCon;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready() {
		AboutProg = GetNode<AcceptDialog>("AboutProg");
		AboutProg.Size = new Vector2I(355, 190);

		YslovHelp = GetNode<AcceptDialog>("YslovHelp");
		SimHelp = GetNode<AcceptDialog>("SimHelp");
		GrafHelp = GetNode<AcceptDialog>("GrafHelp");
		//YslovHelp.Size = new Vector2I(355, 190);

		tabCon = GetTree().CurrentScene.GetNode<TabContainer>("%TabCon");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta) {
	}

	public void IndexPressed(int ind) {
		switch (ind) {
			case 0: // о программе 
				AboutProg.Size = new Vector2I(355, 190);
				AboutProg.Visible = true;
				break;
			case 1: //Help
				switch (tabCon.CurrentTab) {
					case 0:
						YslovHelp.Visible = true;
						break;
					case 1:
						SimHelp.Visible = true;
						break;
					case 2:
						GrafHelp.Visible = true;
						break;

				}
				break;
		}
	}
}
