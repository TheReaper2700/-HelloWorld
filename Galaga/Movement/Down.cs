using Galaga;
using System.Numerics;

namespace Galaga.Movement;

public class Down : IMovementStrategy {

    private float speed = 0.0003f;

    public void Scale(float factor) {
        speed *= factor;
    }

    public void Move(Enemy enemy) {
        var pos = enemy.Shape.Position;
        pos.Y -= speed;
        enemy.Shape.Position = pos;
    }
}