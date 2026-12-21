#nullable enable
using Microsoft.Maui.Graphics;

namespace Microsoft.Maui.Layouts
{
	/// <summary>
	/// Provides the margin-inclusive bounds and shrink state used to arrange flex items.
	/// </summary>
	internal interface IFlexLayoutItemBounds
	{
		/// <summary>
		/// Returns the bounds to arrange <paramref name="view"/> in, including its margins.
		/// </summary>
		Rect GetFlexItemBounds(IView view);

		/// <summary>
		/// Whether shrink reduced the item's main-axis allocation in the current layout pass.
		/// </summary>
		bool IsFlexItemShrunk(IView view);
	}
}
