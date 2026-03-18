namespace FactPDA.Models
{
    /// <summary>
    /// 입고처리
    /// </summary>
    public class MB050110 : BaseModel
    {
        public string POInDate { get; set; } // 입고일자

        public decimal QTY { get; set; } // 수량(B)
        public decimal GQTY { get; set; } // 수량(B)
        public decimal BQTY { get; set; } // 수량(B)
        public decimal AMT { get; set; } // 금액(B)
        public int VAT { get; set; } // 금액(B)
        public string REMK { get; set; } // 비고

    }
}
