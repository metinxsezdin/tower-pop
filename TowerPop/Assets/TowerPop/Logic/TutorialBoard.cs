namespace TowerPop.Logic
{
    public static class TutorialBoard
    {
        public const int MoveCol = 0;
        public const int FromRow = 3;
        public const int ToRow = 2;

        // Sütun 0..7, satır 0 tepede. Hazır eşleşme yok. (0,3)<->(0,2):
        // satır 2'de sütun 7-0-1 sarı üçlü; silinince alttan G,G çıkar ve
        // sütun 2'deki G ile zincir 2.
        static readonly string[] Rows =
        {
            "RBPRYBGP",
            "BRYGPRBY",
            "GYGBRPBY",
            "YGBPBRYP",
            "PBRYGBPR",
            "RPYBRYGB",
        };

        const string Letters = "RBYGP";

        public static Board Create(IColorSource source, uint seed)
        {
            var board = new Board(source, Rows.Length, seed);
            for (int r = 0; r < Rows.Length; r++)
                for (int c = 0; c < Board.Cols; c++)
                    board.Set(c, r, Cell.Of(Letters.IndexOf(Rows[r][c])));
            board.FillEmpty();
            return board;
        }
    }
}
