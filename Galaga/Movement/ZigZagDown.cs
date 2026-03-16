using Galaga;
using System;

namespace Galaga.Movement;

public class ZigZagDown : IMovementStrategy {

    private float speed = 0.0003f;
    private float amplitude = 0.05f;
    private float period = 0.045f;

    private float startX;
    private float startY;

    public void Scale(float factor) {
        speed *= factor;
    }

    public void Move(Enemy enemy) {

        if (startX == 0) {
            startX = enemy.Shape.Position.X;
            startY = enemy.Shape.Position.Y;
        }

        float y = enemy.Shape.Position.Y - speed;

        float x = startX + amplitude *
            (float)Math.Sin(2 * Math.PI * (startY - y) / period);

        enemy.Shape.Position = new System.Numerics.Vector2(x, y);
    }
}