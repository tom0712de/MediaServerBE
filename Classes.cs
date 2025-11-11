namespace MovieScope{

public class Movie{
  public string id{get;set;} = "noInfo";
  public string type{get;set;} = "";
  public image primaryImage{get;set;} = new image{url =""};
  public string primaryTitle{get; set;} = "";
  public string path{get;set;} = "";
  public string plot{get;set;} = "noInfo";
  public string[] genres{get;set;} =[];
}
public class image{
  public string url{get;set;}="";
}
public class Config{
  public string moviePath{get;set;} ="";
  public string movieDataPath{get;set;} ="";
  public Movie newestMovie{get;set;} =new Movie();
}
} 


