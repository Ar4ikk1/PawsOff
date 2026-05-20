using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using PawsOff.Level.Graph;

namespace PawsOff.Characters.Cats.State;

public class FleeingState : ICatState
{
    private Vector2 _fleeDirection;
    private bool _isInitialized = false;
    private static readonly Random _random = new Random();
    public bool IsImmuneTo(BaseCat cat, Effect effect) => true;

    public void Update(BaseCat cat, GameTime gameTime)
    {
        // 1. ПЕРЕВІРКА ДОСЯГНЕННЯ НОДИ
        // Перевіряємо, чи координати ноди знаходяться всередині хітбокса кота
        if (cat.Hitbox.Contains((int)cat.TargetNode.Position.X, (int)cat.TargetNode.Position.Y))
        {
            // Шукаємо максимальну відстань серед сусідів
            int maxDistance = -1;
            foreach (var neighbor in cat.TargetNode.Neighbors)
            {
                if (neighbor.DistanceToTarget > maxDistance)
                {
                    maxDistance = neighbor.DistanceToTarget;
                }
            }

            // Якщо ми дійшли до точки, звідки всі шляхи ведуть тільки назад (до курочки),
            // це означає, що ми на краю графа (на точці спавну). Кіт успішно втік!
            if (maxDistance <= cat.TargetNode.DistanceToTarget)
            {
                cat.Mediator.NotifyCatDestroyed(cat);
                return;
            }

            // Збираємо всіх кандидатів з максимальною відстанню
            var candidates = new List<RoomNode>();
            foreach (var neighbor in cat.TargetNode.Neighbors)
            {
                // За правилами втечі ми ігноруємо висоту (Height), тому не перевіряємо її
                if (neighbor.DistanceToTarget == maxDistance)
                {
                    candidates.Add(neighbor);
                }
            }

            // Обираємо випадкову ноду серед рівнозначних
            cat.TargetNode = candidates[_random.Next(candidates.Count)];
        }

        // 2. РУХ ДО ЦІЛІ
        // Рахуємо вектор напрямку від кота до нової (або поточної) цільової ноди
        Vector2 direction = cat.TargetNode.Position - cat.ExactPosition;
        
        // Захист від ділення на нуль
        if (direction.LengthSquared() > 0.001f)
        {
            direction.Normalize();
        }

        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        
        // Кіт, що тікає, зазвичай біжить трохи швидше (наприклад, множимо крок на 1.5f)
        Vector2 newExactPosition = cat.ExactPosition + direction * (cat.Step * 1.5f) * deltaTime;

        var newCoords = new Rectangle(
            (int)Math.Round(newExactPosition.X),
            (int)Math.Round(newExactPosition.Y),
            cat.Hitbox.Width, 
            cat.Hitbox.Height);

        // Кіт у паніці, він ігнорує медіатора, захисників і просто летить по графу
        cat.GoTo(newCoords);
    }

    public void TakeDamage(BaseCat cat, int damage, Effect effect)
    {
        // Кіт тікає, йому вже байдуже на воду та клубочки. Метод порожній.
    }
    public int Attack(BaseCat cat)
    {
        return 0; 
    }
}