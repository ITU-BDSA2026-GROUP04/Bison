using CsvHelper;

public record Taxon
{
  
    public Taxon super;

    public string taxonId;
    public List<Taxon> subs = new List<Taxon>();

    public string vernacularName;
    public string parentNameUsageID;

    public void setSuper(Taxon super)
    {
        this.super = super;
    }

    public void addSub(Taxon sub)
    {
        subs.Add(sub);
    }

    public void setVernacularName(string vernacularName)
    {
        this.vernacularName = vernacularName;
    }

    public Taxon getSuper()
    {
        return super;
    }

    public List<Taxon> getSub()
    {
       return subs; 
    }

    
}