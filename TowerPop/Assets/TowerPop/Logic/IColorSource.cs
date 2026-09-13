namespace TowerPop.Logic
{
    public interface IColorSource
    {
        /// (col, row) hücresine konacak rengi döndürür. Çağrıldığında hücre boştur;
        /// üstündeki hücreler dolu, altındakiler boştur.
        int NextColor(Board board, int col, int row);
    }
}
