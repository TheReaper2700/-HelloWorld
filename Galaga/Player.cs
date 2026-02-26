namespace Galaga;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;

public class Player : Entity {
    private float moveLeft = 0.0f;
    private float moveRight = 0.0f;
     private const float MOVEMENT_SPEED = 0.01f;

    public Player(DynamicShape shape, IBaseImage image) : base(shape, image) {
        
    }


    public void Move() {
           Shape.Move(); 
           // Venstre grænse
           if (Shape.Position.X < 0.0f) {
            var pos = Shape.Position;
            pos.X = 0.0f;
            Shape.Position = pos;
        }
        // Højre grænse
        float maxX = 1.0f - Shape.Extent.X; 
        if (Shape.Position.X > maxX) {
            var pos2 = Shape.Position;
            pos2.X = maxX;
            Shape.Position = pos2;
        }
        // TODO: move the shape and guard against the window borders
    }

    
        public void SetMoveLeft(bool val) {
            if (val) {
                moveLeft = -MOVEMENT_SPEED;
            } else {
                moveLeft = 0.0f;
            }
            UpdateVelocity();
        // TODO:set moveLeft appropriately and call UpdateVelocity()
    }
    



    public void SetMoveRight(bool val) {
        if (val) {
            moveRight = MOVEMENT_SPEED;
        } else {
            moveRight = 0.0f;
        }
        UpdateVelocity();
        // TODO:set moveRight appropriately and call UpdateVelocity()
    }

    private void UpdateVelocity() {
        var dyn = Shape as DynamicShape;
        if (dyn != null) {
            dyn.Velocity.X = moveLeft + moveRight;
        }
    }

    public void KeyHandler(KeyboardAction action, KeyboardKey key) {
        if (action == KeyboardAction.KeyPress) {
            switch (key) {
                case KeyboardKey.Left:
                    SetMoveLeft(true);
                    break;
                case KeyboardKey.Right:
                    SetMoveRight(true);
                    break;
            }
         
        } else if (action == KeyboardAction.KeyRelease) {
            switch (key) {
                case KeyboardKey.Left:
                    SetMoveLeft(false);
                    break;
                case KeyboardKey.Right:
                    SetMoveRight(false);
                    break;

            }
          
        }   
    }
    
    

}
