using Classes; 
using System;
using System.IO;
using System.Collections;
using System.Text.Json;
using System.Text;
using System.Net;
using Microsoft.Extensions.FileProviders;

using System.Web;


var builder = WebApplication.CreateBuilder(args);

string fileDir="/home/tom/movies"; //Placeholder pobably not needed
string JsonPath="/home/tom/movies/JsonFiles/Movie_infoJSOn.txt";
Movie newestMovieJson= new Movie();
builder.WebHost.ConfigureKestrel(options =>
{
    options.Listen(IPAddress.Any, 5000);  // Listen on all IPs
});


// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin()  // Angular frontend
               .AllowAnyMethod()
               .AllowAnyHeader();
               
    });
});

var app = builder.Build();
app.UseCors();
app.UseHttpsRedirection();


var env = app.Environment;
string rootPath = env.ContentRootPath;
string configFilePath = Path.Combine(rootPath, "config.txt"); // Ensure the correct file name

Config config = JsonSerializer.Deserialize<Config>(File.ReadAllText(configFilePath));
fileDir = config.moviePath; 
JsonPath = config.movieDataPath;
newestMovieJson = config.newestMovie;



app.UseStaticFiles(new StaticFileOptions
    {
    FileProvider = new PhysicalFileProvider( fileDir),
    RequestPath ="/StaticFiles"
    });
app.UseRouting();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}




Movie [] movieList = new Movie[0];
Movie newestMovie = new Movie() ;



void writeFile(string path,string text){
    File.WriteAllText(path,text);

}



string readFile(string path){
  if(File.Exists(path))
  {
    return File.ReadAllText(path);
  }
  else{
    return ("fileNotFound 404");
  }
}

Movie[] push(Movie[] arr,Movie mov){
  var temp = new Movie[arr.Length+1];
  for(int i = 0;i<arr.Length;i++){
    temp[i] = arr[i];

  }
  
  temp[temp.Length-1] = mov;
  Console.WriteLine(temp.Length);
  return temp;
}

Movie[] remove(Movie[] arr, int Index){
  Movie[] outArr = new Movie[arr.Length-1];
  int y = 0;
  for(int i = 0; i<arr.Length; i++){
    if(i!= Index){

      outArr[y] = arr[i];
      y++;
    }
  }
  return outArr;
}
app.MapPut("/putMovieList" ,(Movie[] movArr)=>
{
  //Console.WriteLine(movArr[1]);
  movieList = movArr;
  Console.WriteLine(movieList);
  writeFile(JsonPath,JsonSerializer.Serialize(movieList)); 


});

app.MapGet("/getMovie{id}",(int id) =>
{
  return Results.Ok(movieList[id]);
});

app.MapGet("/updateMovie",() =>
{

  movieList = JsonSerializer.Deserialize<Movie[]>(readFile(JsonPath)); 

  bool hasFound = false;
  var files = Directory.GetFiles(fileDir); 
  for(int i = 0; i<files.Length;i++){  //check for every file in Dir--> if in MovieList if not add 
    hasFound=false;
    for(int y = 0;y<movieList.Length;y++){
      if(files[i] == movieList[y].path){
        hasFound = true;  
      }
    }
    if(hasFound == false){
      movieList = push(movieList,new Movie{path = files[i]});
    }
    }
  for(int i=0; i<movieList.Length;i++){
    hasFound = false;
    for(int y=0;y<files.Length;y++){
      if(movieList[i].path == files[y]){
        hasFound = true;

      }
    }
    if(hasFound==false){
      movieList =remove(movieList,i);
    }

  }  
 
   
  writeFile(JsonPath,JsonSerializer.Serialize(movieList)); 
  return Results.Ok(files);
  
});
app.MapGet("/getMovieList",() =>{
    Movie [] Movies = JsonSerializer.Deserialize<Movie[]>(readFile(JsonPath)); 
    return Results.Ok(Movies);
    }
    );

app.MapPut("/putNewestMovie",(Movie newMov)=>

    {
      newestMovie = newMov;
      Config tempi = new Config();
      tempi.newestMovie = newMov;
      tempi.moviePath = fileDir;
      tempi.movieDataPath = JsonPath;
      writeFile(configFilePath,JsonSerializer.Serialize(tempi));
      
      Console.WriteLine(JsonSerializer.Serialize(tempi));
      
    });

app.MapGet("/getNewestMovie",()=>{
    Config temp = JsonSerializer.Deserialize<Config>(readFile(configFilePath));
    return Results.Ok(temp.newestMovie);
    });






app.Run();





