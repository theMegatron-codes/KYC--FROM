namespace KYC.API.KycForm.Model
{
    public class Form
    {
        
            public int Id { get; set; }               
            public string? FullName { get; set; }
            public DateTime? DOB { get; set; }
           public string? Email { get; set; }        
            public string? Phone { get; set; }         
            public int ProvinceId { get; set; }      
            public int DistrictId { get; set; }       
            public int MunicipalityId { get; set; }  
            public string? WardNo { get; set; }        
            public string? Tole { get; set; }          
        

    }
}
