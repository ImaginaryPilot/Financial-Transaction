using System.Buffers;
using System.Buffers.Text;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace RUG.WebEng.Group30.Backend.Models;

// This class is just written to import the movie data from the json file
// into the database. It first parses the JSON into a list of objects (of
// type JsonMovieModel) and then adds each of these items to the Database.
// It is painfully slow.
public class DatabaseSeeder
{
    
}
