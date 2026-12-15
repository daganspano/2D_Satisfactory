using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace _2D_Satisfactory.Components;

/// <summary>
/// Provides the keyboard and gamepad navigation shared by lists of selectable items, such as buttons, recipes, and inventory items.
/// </summary>
public static class MenuNavigation
{
    #region Public Methods

    /// <summary>
    /// Moves an index to the previous or next item when the matching keyboard or gamepad input is first pressed, wrapping around at either end of the list.
    /// Vertical lists also use Tab / Shift + Tab, D-pad up / down, and the left thumbstick. Horizontal lists also use D-pad left / right and the right thumbstick.
    /// </summary>
    /// <param name="index">The current index, or -1 if no item is selected. Set to the new index when the input moves it.</param>
    /// <param name="itemCount">The number of items in the list.</param>
    /// <param name="previousKey">The keyboard key that moves to the previous item.</param>
    /// <param name="nextKey">The keyboard key that moves to the next item.</param>
    /// <param name="isHorizontal">True to navigate left and right; false to navigate up and down.</param>
    /// <param name="wasPreviouslyPrevious">Whether the previous-item input was held during the last update. Set to its current state for the next update.</param>
    /// <param name="wasPreviouslyNext">Whether the next-item input was held during the last update. Set to its current state for the next update.</param>
    /// <returns>True if the input moved the index; otherwise, false.</returns>
    public static bool TryMoveIndex(
        ref int index, 
        int itemCount, 
        Keys previousKey, 
        Keys nextKey, 
        bool isHorizontal, 
        ref bool wasPreviouslyPrevious, 
        ref bool wasPreviouslyNext
    )
    {
        KeyboardState keyboardState = Keyboard.GetState();
        GamePadState gamePadState = GamePad.GetState(PlayerIndex.One);

        // Get whether the keyboard is previous or next
        bool isPrevious = keyboardState.IsKeyDown(previousKey);
        bool isNext = keyboardState.IsKeyDown(nextKey);

        // Combine with the inputs for the list's direction
        if (isHorizontal)
        {
            float thumbStickX = gamePadState.ThumbSticks.Right.X;
            isPrevious |= gamePadState.IsButtonDown(Buttons.DPadLeft) || thumbStickX < 0;
            isNext |= gamePadState.IsButtonDown(Buttons.DPadRight) || thumbStickX > 0;
        }
        else
        {
            bool isTabDown = keyboardState.IsKeyDown(Keys.Tab);
            bool isLeftShiftDown = keyboardState.IsKeyDown(Keys.LeftShift);
            float thumbStickY = gamePadState.ThumbSticks.Left.Y;
            isPrevious |= (isTabDown && isLeftShiftDown) || gamePadState.IsButtonDown(Buttons.DPadUp) || thumbStickY > 0;
            isNext |= (isTabDown && !isLeftShiftDown) || gamePadState.IsButtonDown(Buttons.DPadDown) || thumbStickY < 0;
        }

        // Update the index, wrapping around if necessary
        bool hasMoved = true;
        if (isNext && !wasPreviouslyNext) index = (index + 1) % itemCount;
        else if (isPrevious && !wasPreviouslyPrevious) index = index <= 0 ? itemCount - 1 : index - 1;
        else hasMoved = false;

        // Set previous state for next update
        wasPreviouslyPrevious = isPrevious;
        wasPreviouslyNext = isNext;

        return hasMoved;
    }

    #endregion
}
