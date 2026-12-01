//Dafny file: Promise something about the result, then Dafny proves that the promise is kept, for every output
//Implement filter mechanism using dafny function

//Declaration from assignment week7

module Models{
    class {:extern} Taxon {
        function {:extern} isSubTaxon(ancestor: Taxon): bool
    }

    class {:extern} Observation {
        function {:extern} {:axiom} getTaxon(): Taxon 
    }

    function FilterBy(root: Taxon, obs: seq<Observation>): seq<Observation>
    decreases |obs|
    
    //ensure that all observations with the root or subtaxon to root is in the filtered observations
    //Nothing that should be included gets left out
    ensures forall o :: o in obs && (o.getTaxon().isSubTaxon(root) || o.getTaxon() == root) ==> o in FilterBy(root,obs)
    
    //Ensure that all observations in Filterby comes from obs and is either the root or a subtaxon to the root
    //Nothing unwanted gets icluded
    ensures forall o :: o in FilterBy(root,obs) ==> o in obs && (o.getTaxon().isSubTaxon(root) || o.getTaxon() == root)
    
    {
        if |obs| == 0 then 
            [] // Base case: empty sequence
        else 
            var filteredObs:= FilterBy(root, obs[1..]); //recursively call FilterBy decreasing the number of observations with 1 each time
            if obs[0].getTaxon() == root || obs[0].getTaxon().isSubTaxon(root) //if taxon is root or subTaxon
            then [obs[0]] + filteredObs //add the observation to the filtered obs
            else filteredObs //if not just return the filteredObs
    }
}