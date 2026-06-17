using UnityEngine;

public class Controller : Mover
{
    // Variables
    public KeyCode GoUpKey = KeyCode.W;
    public KeyCode GoDownKey = KeyCode.S;
    public KeyCode GoLeftKey = KeyCode.A;
    public KeyCode GoRightKey = KeyCode.D;
    public KeyCode ShootKey = KeyCode.F;
    public KeyCode ShiftUp = KeyCode.UpArrow;
    public KeyCode ShiftDown = KeyCode.DownArrow;
    public KeyCode ShiftLeft = KeyCode.LeftArrow;
    public KeyCode ShiftRight = KeyCode.RightArrow;
    public KeyCode GoSlow = KeyCode.LeftShift;
    public KeyCode GoFast = KeyCode.RightShift;
    public KeyCode Teleport = KeyCode.T;

    public int VerticalDirection = 0;
    public int HorizontalDirection = 0;
    public bool SpeedIncrease = false;
    public bool SpeedDecrease = false;
   
    // Start the instance properly
    protected override void Start()
    {
        // Inherited from Mover.
        base.Start(); 
    }

    public virtual void DropAllInput()
    {
        HorizontalDirection = 0;
        VerticalDirection = 0;
    }

    // Every frame runs Update().
    void Update()
    {
        // Asign 2 axises to our input.
        if (Input.GetKeyDown(GoUpKey)) { VerticalDirection = VerticalDirection + 1; }
        if (Input.GetKeyUp(GoUpKey)) { VerticalDirection = VerticalDirection - 1; }
        if (Input.GetKeyDown(GoDownKey)) { VerticalDirection = VerticalDirection - 1; }
        if (Input.GetKeyUp(GoDownKey)) { VerticalDirection = VerticalDirection + 1; }
        if (Input.GetKeyDown(GoLeftKey)) { HorizontalDirection = HorizontalDirection - 1; }
        if (Input.GetKeyUp(GoLeftKey)) { HorizontalDirection = HorizontalDirection + 1; }
        if (Input.GetKeyDown(GoRightKey)) { HorizontalDirection = HorizontalDirection + 1; }
        if (Input.GetKeyUp(GoRightKey)) { HorizontalDirection = HorizontalDirection - 1; }

        // Check if we are holding down the alt keys.
        if (Input.GetKeyDown(GoSlow)) { SpeedDecrease = true; }
        if (Input.GetKeyUp(GoSlow)) { SpeedDecrease = false; }
        if (Input.GetKeyDown(GoFast)) { SpeedIncrease = true; }
        if (Input.GetKeyUp(GoFast)) { SpeedIncrease = false; }

        // Shifting instantly in whatever direction.
        if (Input.GetKeyDown(ShiftUp)) { base.ShiftPawn(1,0); }
        if (Input.GetKeyDown(ShiftDown)) { base.ShiftPawn(-1,0); }
        if (Input.GetKeyDown(ShiftLeft)) { base.ShiftPawn(0,-1); }
        if (Input.GetKeyDown(ShiftRight)) { base.ShiftPawn(0,1); }

        // Extra Keys
        if (Input.GetKeyDown(Teleport)) { base.RandomPosition(); }
        if (Input.GetKeyDown(ShootKey)) { base.MakeShot(HorizontalDirection, VerticalDirection); }

        // If we have any actual movement input whatsoever, do real movement.
        if (VerticalDirection != 0 || HorizontalDirection != 0)
        {
            base.MovePawn(VerticalDirection, HorizontalDirection, SpeedIncrease, SpeedDecrease);
        }
    }
}
