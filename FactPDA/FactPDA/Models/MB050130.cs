namespace FactPDA.Models
{
    /// <summary>
    /// 발주조회
    /// </summary>
    public class MB050130 : BaseModel
    {
        // 추가영역
        public string REQ_STDT { get; set; } // 납기일자-시작
        public string REQ_ENDT { get; set; } // 납기일자-종료
        //public string PORD_NO_SQ { get; set; } // 발주번호 + 순번 (조회용)
        public string FIND_VEND_NM { get; set; } // 거래처명 조회


        // 기본영역
        public string POrderNo { get; set; } // 발주번호
        public string ItemCd { get; set; } // 품번
        public string ItemNm { get; set; } // 품명
        //public decimal Qty { get; set; } // 발주수량
        public decimal ReqQty { get; set; } // 발주수량
        public string CustomerNm { get; set; } // 거래처명
        public string POrderCustCd { get; set; } // 거래처명
        //public string ComYn { get; set; } // 완료여부
        public int Seq { get; set; } // 발주순번
        public string Unit { get; set; } // 단위
        public decimal Price { get; set; } // 단가


        public string POInItemNo { get; set; } // 입고번호
        public string POInCustCdNm { get; set; } // 입고거래처명
        public string POInDate { get; set; } // 입고일자
        public decimal Qty { get; set; } // 양품수량
        public string ComYn { get; set; } // 완료여부

    }
}
