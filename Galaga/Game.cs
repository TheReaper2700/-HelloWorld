namespace Galaga;

using DIKUArcade;
using DIKUArcade.GUI;
using DIKUArcade.Input;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Events;
using DIKUArcade.Physics; 
using System.Numerics;
using System.Collections.Generic;
using Galaga.GameEvents;  
using Galaga.Movement;

public class Game : DIKUGame {

    private Player player;
    private EntityContainer<Enemy> enemies;
    private EntityContainer<PlayerShot> playerShots;
    private IBaseImage playerShotImage;
    private GameEventBus gameEventBus;  
    private AnimationContainer enemyExplosions;
    private List<Image> explosionStrides;

    private const int EXPLOSION_LENGTH_MS = 500;    
    
    public Game(WindowArgs windowArgs) : base(windowArgs) {

        // Flyttet op så den kan gives til Enemy
        gameEventBus = new GameEventBus();
        gameEventBus.Subscribe<AddExplosionEvent>(AddExplosion);

        player = new Player(
            new DynamicShape(new Vector2(0.45f, 0.1f),
                new Vector2(0.1f, 0.1f)),
            new Image("Galaga.Assets.Images.Player.png"));
        
        List<Image> images =
            ImageStride.CreateStrides(4,
                "Galaga.Assets.Images.BlueMonster.png");

        const int numEnemies = 8;
        enemies = new EntityContainer<Enemy>(numEnemies);

        for (int i = 0; i < numEnemies; i++) {
            enemies.AddEntity(new Enemy(
                new DynamicShape(
                    new Vector2(0.1f + (float)i * 0.1f, 0.9f),
                    new Vector2(0.1f, 0.1f)),
                new ImageStride(80, images),
                gameEventBus,
                new ZigZagDown()
            ));
        }

        playerShots = new EntityContainer<PlayerShot>();
        playerShotImage =
            new Image("Galaga.Assets.Images.BulletRed2.png");

        enemyExplosions = new AnimationContainer(numEnemies);
        explosionStrides =
            ImageStride.CreateStrides(8,
                "Galaga.Assets.Images.Explosion.png");
    }

    private void IterateShots() {
        playerShots.Iterate(shot => {

            shot.Shape.Move();

            if (shot.Shape.Position.Y > 1.0f) {
                shot.DeleteEntity();
            } else {
                enemies.Iterate(enemy => {

                    if (CollisionDetection.Aabb(
                            shot.Shape.AsDynamicShape(),
                            enemy.Shape).Collision) {

                        shot.DeleteEntity();
                        enemy.DestroyEnemy();  // ← ændret
                    }
                });
            }
        });
    }

    public void AddExplosion(AddExplosionEvent addExplosionEvent) {
        enemyExplosions.AddAnimation(
            new StationaryShape(
                addExplosionEvent.Position,
                addExplosionEvent.Extent),
            EXPLOSION_LENGTH_MS / 8,
            new ImageStride(
                EXPLOSION_LENGTH_MS / 8,
                explosionStrides));
    }

    public override void Render(WindowContext context) {
        player.RenderEntity(context);
        enemies.RenderEntities(context);
        playerShots.RenderEntities(context);
        enemyExplosions.RenderAnimations(context);  
    }

    public override void Update() {
        player.Move();
        IterateShots();
        enemies.Iterate(enemy => enemy.Move());
        gameEventBus.ProcessEvents();  
    }

    public override void KeyHandler(
        KeyboardAction action,
        KeyboardKey key) {

        player.KeyHandler(action, key);

        if (action == KeyboardAction.KeyRelease &&
            key == KeyboardKey.Space) {

            Vector2 shotPosition = new Vector2(
                player.Shape.Position.X +
                player.Shape.Extent.X / 2.0f - 0.004f,
                player.Shape.Position.Y +
                player.Shape.Extent.Y / 2.0f);

            playerShots.AddEntity(
                new PlayerShot(shotPosition,
                    playerShotImage));
        }
    }
}