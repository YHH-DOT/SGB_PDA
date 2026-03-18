namespace FactPDA.Models
{
    /// <summary>
    /// 작업지시서조회
    /// </summary>
    public class MB010100 : BaseModel
    {
        // 추가사항
        //public string PDIR_NO_SQ { get; set; } // 지시번호+SQ (화면에 표시하기위한 용도)
        public string PDIR_STDT { get; set; } // 시작지시일자
        public string PDIR_ENDT { get; set; } // 종료지시일자

        // 기본영역
        public string WorkOrderDt { get; set; } // 작업지시일자
        public string WorkOrderNo { get; set; } // 작업지시번호
        public string ItemNm { get; set; } // 품명
        public string ItemCd { get; set; } // 품번
        public string Qty { get; set; } // 작업지시수량
        public string GoodQty { get; set; } // 양품수량
        public string BadQty { get; set; } // 불량수량
        public decimal WorkQTY { get; set; } // 총수량
        public string ComYn { get; set; } // 불량수량

    }
}
