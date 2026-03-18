namespace FactPDA.Models
{
    /// <summary>
    /// 코드헬드 공용모델
    /// </summary>
    public class CODEHELP_CODE : BaseModel
    {
        public string ID { get; set; } // 코드
        public string NM { get; set; } // 코드명
        public string SEQ { get; set; } //코드순번

    }

    public class CODEHELP_TEAM : BaseModel
    {
        public string US_ID { get; set; } // 유저코드
        public string US_NM { get; set; } // 유저명
        public string GR_NM { get; set; } //그룹코드
        public string GR_ID { get; set; } //그룹명

    }

    public class CODEHELP_EQUI : BaseModel
    {
        public string EquiCd { get; set; } // 코드
        public string EquiCls { get; set; } // 설비구분
        public string EquiNm { get; set; } // 코드명
        public string EquiSet { get; set; } // 설비위치
    }

    public class CODEHELP_VEND_NO : BaseModel
    {
        public string VEND_NO { get; set; } // 코드
        public string VEND_NM { get; set; } // 코드명
    }

    public class CODEHELP_EQUI_CD : BaseModel
    {
        public string EQUI_CD { get; set; } // 설비코드
        public string EQUI_NM { get; set; } // 설비명
        public string EQUI_SIZE { get; set; } // 규격
    }
    


    //public class CODEHELP_ITEMM_CLS : BaseModel
    //{
    //    public string ID { get; set; } // 품목구분
    //    public string NM { get; set; } // 품목구분명
    //}

    //public class CODEHELP_WACD : BaseModel
    //{
    //    public string ID { get; set; } // 창고코드
    //    public string NM { get; set; } // 창고명
    //}


}
