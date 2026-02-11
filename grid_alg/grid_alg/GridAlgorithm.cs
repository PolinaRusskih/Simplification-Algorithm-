using GeomObjectsLib;
using GridLib;
using MapDataLib;
using System;
using System.Collections.Generic;

namespace AlgorithmLib
{
    /// <summary>
    /// The algorithm for simplifying various spatial objects on the basis of multilevel grid structure 
    /// and model of topological relations for objects located in one cell
    /// </summary>
    public class GridAlgorithm
    {
        Map map;
        Tree tree;
        const int RemainPointWeight = 2;
        public GridAlgorithm(Map inputMap, Tree tree)
        {
            map = inputMap;
            this.tree = tree;
        }
       public List<Node> GetCellList(int objId, GeometryType geometry)
        {
            var mapObj = tree.Root.items.Find(x => x.Id == objId && x.Geometry.CompareTo(geometry) == 0);
            if (mapObj == null)
                return null;
            var cellAddresses = mapObj.Path;
            var cellList = new List<Node>();
            foreach( var path in cellAddresses)
            {
                var current = tree.Root;
                for(var i=1; i<path.Length; i++)
                {
                    switch(path[i])
                    {
                        case '0': current = current.DownLeft; break;
                        case '1': current = current.UpLeft; break;
                        case '2': current = current.UpRight; break;
                        case '3': current = current.DownRight; break;
                    }
                }
                cellList.Add(current);
            }
            return cellList;
        }
        public void Process( double parametr)
        {
            foreach (var mapData in map.MapLayers)
            {
                if(mapData.Geometry == GeometryType.Point)
                {
                    continue;
                }
                foreach (var pair in mapData.MapObjDictionary)
                {
                    var cellList = GetCellList(pair.Key, mapData.Geometry);
                    var chain = pair.Value;
                    chain[0].Weight = RemainPointWeight;
                    chain[chain.Count - 1].Weight = RemainPointWeight;
                    var cellIndex = 0;
                    var i = 0;
                    var tail = i;
                    while (cellIndex < cellList.Count)
                    {
                        bool isInCell = cellList[cellIndex].CellSquare.IsIn(chain[tail]);
                        if(!isInCell)
                        {
                            cellIndex++;
                            continue;
                        }
                        while (tail < chain.Count-1 && isInCell)
                        {
                            tail++;
                            isInCell = cellList[cellIndex].CellSquare.IsIn(chain[tail]);
                            if(!isInCell)
                            {
                                tail--;
                                break;
                            }
                        }
                        if (cellList[cellIndex].Size.CompareTo(tree.MinSize) > 0)
                        {
                            Simplify(i, tail, chain, parametr);
                        }
                        else
                        {
                            SimplifySmallCell(i, tail, chain, cellList[cellIndex]);                            
                        }
                        cellIndex++;
                        tail++;
                        i = tail;
                        if (tail >= chain.Count)
                            break;
                    }
                    chain.RemoveAll(point => point.Weight < RemainPointWeight);
                    if (mapData.Geometry== GeometryType.Polygon)
                    {
                        if (chain[0].CompareTo(chain[chain.Count-1])!=0)
                        {
                            chain.Add(chain[0]);
                        }
                    }
                }
            }
        }

        public void Simplify( int startInx, int endInx, List<MapPoint> chain, double parametr)
        {
            var indStart = startInx;
            int i = indStart;
            while (i <= endInx)
            {
                bool isLine = true;
                int indEnd = indStart + 2;
                while (indEnd <= endInx && isLine)
                {
                    Line line;
                    if (indEnd < chain.Count && chain[indStart].CompareTo(chain[indEnd]) == 0)
                    {
                        break;
                    }
                    try
                    {
                        line = new Line(chain[indStart], chain[indEnd]);
                    }
                    catch (LineCoefEqualsZeroException e)
                    {
                        throw new ApplicationException(e.Message);
                    }

                    for (int j = indStart + 1; j < indEnd; j++)
                    {
                        var dist = line.GetDistance(chain[j]);
                        if (dist > parametr)
                        {
                            isLine = false;
                            indEnd--;
                            break;
                        }
                    }
                    indEnd++;
                }
                indEnd--;
                i = indEnd;
                chain[indStart].Weight = RemainPointWeight;
                if (indEnd < chain.Count)
                {
                    chain[indEnd].Weight = RemainPointWeight;
                }
                else
                {
                    chain[chain.Count - 1].Weight = RemainPointWeight;
                }
                indStart = i;
            }
        }
        public void SimplifySmallCell(int indStart, int indEnd, List<MapPoint> chain, Node cell)
        {
            if(cell.keys.Count <2)
            {
                if((indEnd - indStart <2) || (indEnd == chain.Count - 1))
                {
                    chain[indEnd].Weight = RemainPointWeight;
                }
                else  
                {
                    chain[indStart + (indEnd - indStart) / 2].Weight = RemainPointWeight;
                }
                return;
            }

            if (cell.container == null)
            {
                tree.FillingContainerOfNineIntersections(cell);
            }
            List<ModelOfNineIntersections> modelsList = null;
            if (cell.keys[chain[indStart].Id] > 1)
            {
                modelsList = cell.container.GetListsOfModels(chain[indStart].Id, chain[indStart],chain[indEnd]);
                if (modelsList == null)
                    throw new ArgumentNullException("Model9 not found for "+ chain[indStart].Id);
            }
            else
            {
                modelsList = cell.container.GetListsOfModels(chain[indStart].Id);
            }
            bool IsPoint = false;
            foreach (var model in modelsList)
            {
                if (model.ObjectsAreDisjoint())
                    continue;
                if(model.ObjectsAreEquals())
                {
                    chain[indStart].Weight = RemainPointWeight;
                    chain[indEnd].Weight = RemainPointWeight;
                    continue;
                }
                
                if (model.PointIntesection != null)
                {
                    for(int j = indStart; j <= indEnd; j++)
                    {
                        if (chain[j].DistanceToVertex(model.PointIntesection) < 0.1)
                        {
                            chain[j].Weight = RemainPointWeight;
                            IsPoint = true; break;
                        }
                    }
                }
            }
            if(!IsPoint)
            {
                //chain[indStart+(indEnd - indStart) / 2].Weight = RemainPointWeight;
                Simplify(indStart, indEnd, chain, cell.Size / 2);
            }
        }
    }
}
