namespace FactPDA.Models
{
    /// <summary>
    /// 재고조회
    /// </summary>
    public class MB070100 : BaseModel
    {
        // 추가영역


        // 기본영역

        public string ITEMCD { get; set; } // 품목코드
        public string ITEMNM { get; set; } // 품목코드
        public string ITEMCLSNM { get; set; } // 품목코드
        public string UNIT { get; set; } // 품목코드
        public string SIZE { get; set; } // 품목코드
        public decimal YQTY { get; set; } // 단가
        public decimal QTY { get; set; } // 이월수량


    }
}
