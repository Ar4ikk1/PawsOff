using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Characters.Defenders.Decorator;
using PawsOff.Characters.Defenders.FactoryMethod;
using PawsOff.Level.Placement;
using PawsOff.Mediator;

namespace PawsOff.UI.Controlers;

public class PlacementController
{
    private List<PlacementSlot> _slots;
    private ILevelMediator _levelMediator;
    private DefenderCreator _defenderCreator;
    private DefenderMutator _defenderMutator;
    
    // Стан посадки
    private bool _isPlacing = false;
    private DefenderType _selectedDefenderType;

    public PlacementController(List<PlacementSlot> slots, ILevelMediator levelMediator, 
        DefenderCreator defenderCreator, DefenderMutator defenderMutator)
    {
        _slots = slots;
        _levelMediator = levelMediator;
        _defenderCreator = defenderCreator;
        _defenderMutator = defenderMutator;
    }

    // Викликається з SelectDefenderCommand
    public void SelectDefender(DefenderType type)
    {
        _selectedDefenderType = type;
        _isPlacing = true;
    }

    // Викликається з FieldClickCommand
    public void HandleFieldClick(Point mousePosition)
    {
        if (!_isPlacing) return; // Якщо нічого не вибрано, клік ігнорується

        bool placed = false;

        foreach (var slot in _slots)
        {
            if (!slot.IsOccupied && slot.Bounds.Contains(mousePosition))
            {
                // 1. Створюємо базового захисника по центру слота
                Vector2 spawnPos = new Vector2(slot.Bounds.Center.X - 50, slot.Bounds.Center.Y - 50); // 50 - половина ширини/висоти
                var baseDefender = _defenderCreator.CreateDefender(_selectedDefenderType, spawnPos, _levelMediator);

                // 2. Мутуємо його (даємо щит/шипи з певним шансом)
                var mutatedDefender = _defenderMutator.Mutate(baseDefender, _levelMediator);

                // 3. Застосовуємо баф від самого слота (якщо він є, наприклад SpeedBuff)
                // var finalDefender = slot.PlaceDefender(mutatedDefender); // Розкоментуй, якщо повернула логіку модифікаторів слота

                // 4. Додаємо в гру
                _levelMediator.AddDefender(mutatedDefender);
                slot.IsOccupied = true;
                placed = true;
                break;
            }
        }

        // Незалежно від того, чи посадили успішно, чи клікнули "в молоко" — скидаємо підсвітку
        _isPlacing = false;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D highlightTexture)
    {
        if (!_isPlacing) return;

        // Малюємо підсвітку тільки для вільних слотів
        foreach (var slot in _slots)
        {
            if (!slot.IsOccupied)
            {
                spriteBatch.Draw(highlightTexture, slot.Bounds, Color.Green * 0.5f); // Напівпрозорий зелений
            }
        }
    }
}