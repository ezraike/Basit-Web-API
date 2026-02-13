using basitwebapi.Models;
using Microsoft.AspNetCore.Mvc;

namespace basitwebapi.Controllers;

[ApiController]
[Route("[controller]")]

public class OgrenciController: ControllerBase
{
    
    static List<Ogrenci> ogrenciler = new List<Ogrenci>{
        new Ogrenci{OgrenciID=1,OgrenciAD="Emre"},
        new Ogrenci{OgrenciID=2,OgrenciAD="Ali"},
        new Ogrenci{OgrenciID=3,OgrenciAD="Ceren"}
    };

    [HttpGet]
    
    public List<Ogrenci> Get()
    {
        
        return ogrenciler ;
    }

    [HttpPost]

    public Ogrenci Post(Ogrenci ogrenci1){
        ogrenciler.Add(ogrenci1);
        return ogrenci1;
    }

    [HttpDelete]

    public Ogrenci Delete(Ogrenci ogrenci2){

        ogrenciler.Remove(ogrenci2);
        return ogrenci2;
    }
}