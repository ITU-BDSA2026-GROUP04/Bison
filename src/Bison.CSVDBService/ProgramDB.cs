using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using SimpleDB;

Tree tree = new Tree();
tree.create();

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var observationDb = CSVDatabase<Observation>.Instance;
var commentDb = CSVDatabase<Comment>.Instance;
var proposalDb = CSVDatabase<Proposal>.Instance;

//Get observations. Use our existing Read method to return all observations in the database
app.MapGet("/observations", () => observationDb.Read());

//Post observation. Use our existing Store method to add an observation to the database
app.MapPost("/observation", (Observation obs) =>
{
    observationDb.Store(obs);
    return Results.Ok();
});

//Get comments. Use our existing Read method to return all comments in the database, but filter by observation id
app.MapGet("/comments", (int id) => 
{
    return commentDb.Read().Where(c => c.ObservationId == id);
});

//Post comment. Use our existing Store method to add a comment to the database
app.MapPost("/comment", (Comment comment) =>
{
    
    if(!observationDb.Read().Any(o => o.Id == comment.ObservationId))
    {
        //Check if the observation exists, and if it doesn't then do not store
        return Results.BadRequest("There exists no observation with this id");
    } 

    commentDb.Store(comment);
    return Results.Ok();
    
    
});

//Post proposal. Use our existing Store method to add a comment to the database
app.MapPost("/proposal", (Proposal proposal) =>
{   
    
    if(observationDb.Read().Where(o => o.Id == proposal.ObservationId).Count() == 0)
    {
        //Check if the observation or taxonID exists, and if it doesn't then do not store
        return Results.BadRequest("There exists no observation with this id");
    } else if (!tree.exists(proposal.TaxonId)){
        return Results.BadRequest("There exists no Taxon with this id");
    }
    

    proposalDb.Store(proposal);
    return Results.Ok();
});

//Get proposals. Use our existing Read method to return all proposals in the database, but filter by observation id
app.MapGet("/proposals", (int id) => 
{
    
    return proposalDb.Read().Where(p => p.ObservationId == id);
});



app.Run();

public partial class ProgramDB { }

