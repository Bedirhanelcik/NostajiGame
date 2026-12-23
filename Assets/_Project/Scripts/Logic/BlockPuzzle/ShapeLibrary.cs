using System.Collections.Generic;

namespace NostaljiKapisi.Logic.BlockPuzzle
{
    /// <summary>The default set of pieces for the Block Universe (all orientations listed explicitly).</summary>
    public static class ShapeLibrary
    {
        static IReadOnlyList<BlockShape> _default;

        public static IReadOnlyList<BlockShape> Default => _default ?? (_default = Build());

        static IReadOnlyList<BlockShape> Build()
        {
            return new[]
            {
                BlockShape.Parse("dot", "X", 2),

                BlockShape.Parse("line2_h", "XX", 3),
                BlockShape.Parse("line2_v", "X/X", 3),
                BlockShape.Parse("line3_h", "XXX", 3),
                BlockShape.Parse("line3_v", "X/X/X", 3),
                BlockShape.Parse("line4_h", "XXXX", 2),
                BlockShape.Parse("line4_v", "X/X/X/X", 2),
                BlockShape.Parse("line5_h", "XXXXX", 1),
                BlockShape.Parse("line5_v", "X/X/X/X/X", 1),

                BlockShape.Parse("square2", "XX/XX", 3),
                BlockShape.Parse("square3", "XXX/XXX/XXX", 1),
                BlockShape.Parse("rect2x3", "XXX/XXX", 1),
                BlockShape.Parse("rect3x2", "XX/XX/XX", 1),

                BlockShape.Parse("corner_tl", "XX/X.", 2),
                BlockShape.Parse("corner_tr", "XX/.X", 2),
                BlockShape.Parse("corner_bl", "X./XX", 2),
                BlockShape.Parse("corner_br", ".X/XX", 2),

                BlockShape.Parse("bigcorner_bl", "X../X../XXX", 1),
                BlockShape.Parse("bigcorner_tl", "XXX/X../X..", 1),
                BlockShape.Parse("bigcorner_tr", "XXX/..X/..X", 1),
                BlockShape.Parse("bigcorner_br", "..X/..X/XXX", 1),

                BlockShape.Parse("tee_down", "XXX/.X.", 2),
                BlockShape.Parse("tee_up", ".X./XXX", 2),
                BlockShape.Parse("tee_right", "X./XX/X.", 2),
                BlockShape.Parse("tee_left", ".X/XX/.X", 2),
            };
        }
    }
}
