// Dafny program FilterWrapper.dfy compiled into C#
// To recompile, you will need the libraries
//     System.Runtime.Numerics.dll System.Collections.Immutable.dll
// but the 'dotnet' tool in .NET should pick those up automatically.
// Optionally, you may want to include compiler switches like
//     /debug /nowarn:162,164,168,183,219,436,1717,1718

using System;
using System.Numerics;
using System.Collections;
[assembly: DafnyAssembly.DafnySourceAttribute(@"// dafny 4.11.0.0
// Command-line arguments: translate cs FilterWrapper.dfy
// FilterWrapper.dfy


module FilterWrapper {
  method getFilteredObservations(root: Taxon, obs: seq<Observation>) returns (FilteredObs: seq<Observation>)
    decreases root, obs
  {
    FilteredObs := FilterBy(root, obs);
  }

  import opened Models
}

module Models {
  function FilterBy(root: Taxon, obs: seq<Observation>): seq<Observation>
    ensures forall o: Observation {:trigger o in FilterBy(root, obs)} {:trigger o.getTaxon()} {:trigger o in obs} :: o in obs && (o.getTaxon().isSubTaxon(root) || o.getTaxon() == root) ==> o in FilterBy(root, obs)
    ensures forall o: Observation {:trigger o.getTaxon()} {:trigger o in obs} {:trigger o in FilterBy(root, obs)} :: (o in FilterBy(root, obs) ==> o in obs) && (o in FilterBy(root, obs) ==> o.getTaxon().isSubTaxon(root) || o.getTaxon() == root)
    decreases |obs|
  {
    if |obs| == 0 then
      []
    else
      var filteredObs: seq<Observation> := FilterBy(root, obs[1..]); if obs[0].getTaxon() == root || obs[0].getTaxon().isSubTaxon(root) then [obs[0]] + filteredObs else filteredObs
  }

  class {:extern} Taxon {
    function {:extern} isSubTaxon(ancestor: Taxon): bool
      decreases ancestor
  }

  class {:extern} Observation {
    function {:extern} {:axiom} getTaxon(): Taxon
  }
}
")]

namespace Dafny {
  internal class ArrayHelpers {
    public static T[] InitNewArray1<T>(T z, BigInteger size0) {
      int s0 = (int)size0;
      T[] a = new T[s0];
      for (int i0 = 0; i0 < s0; i0++) {
        a[i0] = z;
      }
      return a;
    }
  }
} // end of namespace Dafny
internal static class FuncExtensions {
  public static Func<UResult> DowncastClone<TResult, UResult>(this Func<TResult> F, Func<TResult, UResult> ResConv) {
    return () => ResConv(F());
  }
  public static Func<U, UResult> DowncastClone<T, TResult, U, UResult>(this Func<T, TResult> F, Func<U, T> ArgConv, Func<TResult, UResult> ResConv) {
    return arg => ResConv(F(ArgConv(arg)));
  }
  public static Func<U1, U2, UResult> DowncastClone<T1, T2, TResult, U1, U2, UResult>(this Func<T1, T2, TResult> F, Func<U1, T1> ArgConv1, Func<U2, T2> ArgConv2, Func<TResult, UResult> ResConv) {
    return (arg1, arg2) => ResConv(F(ArgConv1(arg1), ArgConv2(arg2)));
  }
}
// end of class FuncExtensions
namespace Models {

  public partial class __default {
    public static Dafny.ISequence<Models.Observation> FilterBy(Models.Taxon root, Dafny.ISequence<Models.Observation> obs)
    {
      if ((new BigInteger((obs).Count)).Sign == 0) {
        return Dafny.Sequence<Models.Observation>.FromElements();
      } else {
        Dafny.ISequence<Models.Observation> _0_filteredObs = Models.__default.FilterBy(root, (obs).Drop(BigInteger.One));
        if (((((obs).Select(BigInteger.Zero)).getTaxon()) == (object) (root)) || ((((obs).Select(BigInteger.Zero)).getTaxon()).isSubTaxon(root))) {
          return Dafny.Sequence<Models.Observation>.Concat(Dafny.Sequence<Models.Observation>.FromElements((obs).Select(BigInteger.Zero)), _0_filteredObs);
        } else {
          return _0_filteredObs;
        }
      }
    }
  }


} // end of namespace Models
namespace FilterWrapper {

  public partial class __default {
    public static Dafny.ISequence<Models.Observation> getFilteredObservations(Models.Taxon root, Dafny.ISequence<Models.Observation> obs)
    {
      Dafny.ISequence<Models.Observation> FilteredObs = Dafny.Sequence<Models.Observation>.Empty;
      FilteredObs = Models.__default.FilterBy(root, obs);
      return FilteredObs;
    }
  }
} // end of namespace FilterWrapper
namespace _module {

} // end of namespace _module
