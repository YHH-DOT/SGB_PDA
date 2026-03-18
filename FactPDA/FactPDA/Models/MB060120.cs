namespace FactPDA.Models
{
    /// <summary>
    /// 출고처리
    /// </summary>
    public class MB060120 : BaseModel
    {

        // 기본영역
        public string PayDt { get; set; } // 등록일자
        public string UseDt { get; set; } // 사용일자
        public string REMK { get; set; } //비고
        public decimal NQty { get; set; } //매출수량
        public decimal PRICE { get; set; } //매출수량
        public decimal AMT { get; set; } // 금액(B)
        public int VAT { get; set; } // 금액(B)

    }
}
