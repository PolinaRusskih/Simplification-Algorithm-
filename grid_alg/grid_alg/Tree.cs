using GeomObjectsLib;
using MapDataLib;
using System;
using System.Collections.Generic;
using System.Xml.Linq;


namespace GridLib
{
    public class Tree
    {
        #region Fields
        /// <summary>
        /// Корневой узел, где хранятся все объекты карты.
        /// </summary>
        public Node Root { get; private set; }

        /// <summary>
        /// Минимальный размер различимой детали на карте
        /// </summary>
        public double MinSize;

        /// <summary>
        /// Count of SubSquares of Tree
        /// </summary>
        private int Count { get; set; } = 0;

        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public Tree()
        {
            Count = 0;
        }

        /// <summary>
        /// Конструктор, где передается карта с объектами. Карта представляет собой квадрат.
        /// </summary>
        /// <param name="map">карта</param>
        /// <param name="mapObjItems">объекты карты</param>
        /// <param name="minsize">минимальный размер различимой детали на карте</param>
        public Tree(Map map, double minsize)
        {
            Count = 1;
            Root = new Node(map.GetCoverage());
            var q = map.GetMapObjItems();
            Root.items = new List<MapObjItem>(q);
            MinSize = minsize;
            Root.NameOfNode = "*";
        }
        #endregion

        #region Methods
        /// <summary>
        /// Method of Adding SubSquares of Tree
        /// </summary>
        public void AddChilds()
        {
            Queue<Node> q = new Queue<Node>();
            if (Root.items.Count <= 1)
            {
                return;
            }
            else
            {
                q.Enqueue(Root);
                while (q.Count > 0)
                {
                    var tmp = q.Dequeue();
                    tmp.AddingInDictionary();

                    if (tmp.keys.Count > 1 && tmp.Size > MinSize)
                    {
                        var childsize = tmp.CellSquare.Side / 2;
                        Square lowleftsquare = new Square(new Point(tmp.CellSquare.LowLeft.X, tmp.CellSquare.LowLeft.Y), new Point(tmp.CellSquare.LowLeft.X, tmp.CellSquare.LowLeft.Y + childsize), new Point(tmp.CellSquare.LowLeft.X + childsize, tmp.CellSquare.LowLeft.Y + childsize), new Point(tmp.CellSquare.LowLeft.X + childsize, tmp.CellSquare.LowLeft.Y));
                        Node ll = new Node(tmp, lowleftsquare, "0");
                        Square upleftsquare = new Square(new Point(tmp.CellSquare.UpLeft.X, tmp.CellSquare.UpLeft.Y - childsize), new Point(tmp.CellSquare.UpLeft.X, tmp.CellSquare.UpLeft.Y), new Point(tmp.CellSquare.UpLeft.X + childsize, tmp.CellSquare.UpLeft.Y), new Point(tmp.CellSquare.UpLeft.X + childsize, tmp.CellSquare.UpLeft.Y - childsize));
                        Node ul = new Node(tmp, upleftsquare, "1");
                        Square uprightsquare = new Square(new Point(tmp.CellSquare.UpRight.X - childsize, tmp.CellSquare.UpRight.Y - childsize), new Point(tmp.CellSquare.UpRight.X - childsize, tmp.CellSquare.UpRight.Y), new Point(tmp.CellSquare.UpRight.X, tmp.CellSquare.UpRight.Y), new Point(tmp.CellSquare.UpRight.X, tmp.CellSquare.UpRight.Y - childsize));
                        Node ur = new Node(tmp, uprightsquare, "2");
                        Square lowrightsquare = new Square(new Point(tmp.CellSquare.LowRight.X - childsize, tmp.CellSquare.LowRight.Y), new Point(tmp.CellSquare.LowRight.X - childsize, tmp.CellSquare.LowRight.Y + childsize), new Point(tmp.CellSquare.LowRight.X, tmp.CellSquare.LowRight.Y + childsize), new Point(tmp.CellSquare.LowRight.X, tmp.CellSquare.LowRight.Y));
                        Node lr = new Node(tmp, lowrightsquare, "3");

                        //Цикл по всем объектам в ячейке
                        foreach (var obj in tmp.items)
                        {
                            int last = -1;
                            int i = -1;
                            int id = obj.Id;
                            var geometry = obj.Geometry;
                            List<MapPoint> points = new List<MapPoint>();
                            List<string> paths = new List<string>();

                            //Цикл по всем точкам кусочка
                            foreach (var p in obj.Points)
                            {
                                Point point = new Point(p.X, p.Y);

                                if (i == -1)
                                {
                                    if (lowleftsquare.IsIn(point) && upleftsquare.IsIn(point) && uprightsquare.IsIn(point) && lowrightsquare.IsIn(point))
                                    {
                                        i = 8;
                                    }
                                    else if (lowleftsquare.IsIn(point) && upleftsquare.IsIn(point))
                                    {
                                        i = 4;
                                    }
                                    else if (upleftsquare.IsIn(point) && uprightsquare.IsIn(point))
                                    {
                                        i = 5;
                                    }
                                    else if (uprightsquare.IsIn(point) && lowrightsquare.IsIn(point))
                                    {
                                        i = 6;
                                    }
                                    else if (lowrightsquare.IsIn(point) && lowleftsquare.IsIn(point))
                                    {
                                        i = 7;
                                    }
                                    else if (lowleftsquare.IsIn(point))
                                    {
                                        paths.Add(tmp.NameOfNode + "0");
                                        last = 0;
                                        i = 0;
                                    }
                                    else if (upleftsquare.IsIn(point))
                                    {
                                        paths.Add(tmp.NameOfNode + "1");
                                        last = 1;
                                        i = 1;
                                    }
                                    else if (uprightsquare.IsIn(point))
                                    {
                                        paths.Add(tmp.NameOfNode + "2");
                                        last = 2;
                                        i = 2;
                                    }
                                    else if (lowrightsquare.IsIn(point))
                                    {
                                        paths.Add(tmp.NameOfNode + "3");
                                        last = 3;
                                        i = 3;
                                    }
                                    AddingPointToListMapPoints(points, p);
                                }
                                else
                                {
                                    //TODO last == -1
                                    if (last == -1)
                                    {
                                        if (i == 4)
                                        {
                                            //Левый нижний
                                            if (lowleftsquare.IsIn(point) && !upleftsquare.IsIn(point) && !lowrightsquare.IsIn(point))
                                            {
                                                last = 0;
                                                AddingPointToListMapPoints(points, p);
                                                paths.Add(tmp.NameOfNode + "0");
                                            }
                                            //Левый верхний
                                            else if (upleftsquare.IsIn(point) && !lowleftsquare.IsIn(point) && !uprightsquare.IsIn(point))
                                            {
                                                last = 1;
                                                AddingPointToListMapPoints(points, p);
                                                paths.Add(tmp.NameOfNode + "1");
                                            }

                                        }
                                        else if (i == 5)
                                        {
                                            //Левый верхний
                                            if (upleftsquare.IsIn(point) && !lowleftsquare.IsIn(point) && !uprightsquare.IsIn(point))
                                            {
                                                last = 1;
                                                AddingPointToListMapPoints(points, p);
                                                paths.Add(tmp.NameOfNode + "1");
                                            }
                                            //Правый верхний
                                            else if (uprightsquare.IsIn(point) && !lowrightsquare.IsIn(point) && !upleftsquare.IsIn(point))
                                            {
                                                last = 2;
                                                AddingPointToListMapPoints(points, p);
                                                paths.Add(tmp.NameOfNode + "2");
                                            }
                                        }
                                        else if (i == 6)
                                        {
                                            //Правый верхний
                                            if (uprightsquare.IsIn(point) && !lowrightsquare.IsIn(point) && !upleftsquare.IsIn(point))
                                            {
                                                last = 2;
                                                AddingPointToListMapPoints(points, p);
                                                paths.Add(tmp.NameOfNode + "2");
                                            }
                                            //Правый нижний
                                            else if (lowrightsquare.IsIn(point) && !lowleftsquare.IsIn(point) && !uprightsquare.IsIn(point))
                                            {
                                                last = 3;
                                                AddingPointToListMapPoints(points, p);
                                                paths.Add(tmp.NameOfNode + "3");
                                            }
                                        }
                                        else if (i == 7)
                                        {
                                            //Правый нижний
                                            if (lowrightsquare.IsIn(point) && !lowleftsquare.IsIn(point) && !uprightsquare.IsIn(point))
                                            {
                                                last = 3;
                                                AddingPointToListMapPoints(points, p);
                                                paths.Add(tmp.NameOfNode + "3");
                                            }
                                            //Левый нижний
                                            else if (lowleftsquare.IsIn(point) && !upleftsquare.IsIn(point) && !lowrightsquare.IsIn(point))
                                            {
                                                last = 0;
                                                AddingPointToListMapPoints(points, p);
                                                paths.Add(tmp.NameOfNode + "0");
                                            }
                                        }
                                        else if (i == 8)
                                        {
                                            //Левый нижний
                                            if (lowleftsquare.IsIn(point) && !upleftsquare.IsIn(point) && !lowrightsquare.IsIn(point))
                                            {
                                                last = 0;
                                                AddingPointToListMapPoints(points, p);
                                                paths.Add(tmp.NameOfNode + "0");
                                            }
                                            //Левый верхний
                                            else if (upleftsquare.IsIn(point) && !lowleftsquare.IsIn(point) && !uprightsquare.IsIn(point))
                                            {
                                                last = 1;
                                                AddingPointToListMapPoints(points, p);
                                                paths.Add(tmp.NameOfNode + "1");
                                            }
                                            //Правый верхний
                                            if (uprightsquare.IsIn(point) && !lowrightsquare.IsIn(point) && !upleftsquare.IsIn(point))
                                            {
                                                last = 2;
                                                AddingPointToListMapPoints(points, p);
                                                paths.Add(tmp.NameOfNode + "2");
                                            }
                                            //Правый нижний
                                            else if (lowrightsquare.IsIn(point) && !lowleftsquare.IsIn(point) && !uprightsquare.IsIn(point))
                                            {
                                                last = 3;
                                                AddingPointToListMapPoints(points, p);
                                                paths.Add(tmp.NameOfNode + "3");
                                            }
                                        }
                                    }
                                    else if (last == 0)
                                    {
                                        //Внутри левого нижнего квадрата
                                        if (lowleftsquare.IsIn(point) && !upleftsquare.IsIn(point) && !lowrightsquare.IsIn(point))
                                        {
                                            AddingPointToListMapPoints(points, p);
                                            last = 0;
                                            continue;
                                        }
                                        //Внутри левого верхнего квадрата
                                        else if (upleftsquare.IsIn(point) && !lowleftsquare.IsIn(point) && !uprightsquare.IsIn(point))
                                        {
                                            MapPoint newmappoint = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(ll, id, geometry, points, p, newmappoint);
                                            i = 1;
                                            last = 1;
                                            paths.Add(tmp.NameOfNode + "1");
                                        }
                                        //Внутри правого нижнего квадрата
                                        else if (lowrightsquare.IsIn(point) && !lowleftsquare.IsIn(point) && !uprightsquare.IsIn(point))
                                        {
                                            MapPoint newmappoint = AdjacentSquareVertical(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(ll, id, geometry, points, p, newmappoint);

                                            i = 3;
                                            last = 3;
                                            paths.Add(tmp.NameOfNode + "3");
                                        }
                                        //Внутри правого верхнего квадрата
                                        else if (uprightsquare.IsIn(point) && !lowrightsquare.IsIn(point) && !upleftsquare.IsIn(point))
                                        {
                                            MapPoint newmappoint = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item1;
                                            Line line = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item2;
                                            //Проходим по левому верхнему квадрату
                                            if (lowleftsquare.UpLeft.X <= newmappoint.X && lowleftsquare.UpRight.X > newmappoint.X)
                                            {
                                                Line line2 = new Line(upleftsquare.UpRight, upleftsquare.LowRight);
                                                var intersectionpoint = new Point(line.GetIntersectionPoint(line2));
                                                var newmapintersectionpoint = new MapPoint { X = intersectionpoint.X, Y = intersectionpoint.Y, Id = id, Weight = points[points.Count - 1].Weight };

                                                AddingPointToListNoAdjacentSquare(ll, ul, id, geometry, points, p, newmappoint, newmapintersectionpoint);

                                                paths.Add(tmp.NameOfNode + "1");

                                            }
                                            //Проходим по правому нижнему квадрату
                                            else if (uprightsquare.LowLeft.X < newmappoint.X && uprightsquare.LowRight.X >= newmappoint.X)
                                            {
                                                //Формируем для добавления в правую нижнюю ячейку

                                                Line line2 = new Line(lowrightsquare.UpLeft, lowrightsquare.LowLeft);
                                                var intersectionpoint = new Point(line.GetIntersectionPoint(line2));
                                                var newmapintersectionpoint = new MapPoint { X = intersectionpoint.X, Y = intersectionpoint.Y, Id = id, Weight = points[points.Count - 1].Weight };

                                                AddingPointToListNoAdjacentSquare(ll, lr, id, geometry, points, p, newmappoint, newmapintersectionpoint);

                                                paths.Add(tmp.NameOfNode + "3");

                                            }
                                            //Проходим по диагонали
                                            else
                                            {
                                                Line line2 = new Line(lowrightsquare.LowLeft, upleftsquare.UpRight);
                                                var intersectionpoint = new Point(line.GetIntersectionPoint(line2));
                                                var newmapintersectionpoint = new MapPoint { X = intersectionpoint.X, Y = intersectionpoint.Y, Id = id, Weight = points[points.Count - 1].Weight };

                                                AddingPointToListAdjacentSquare(ll, id, geometry, points, p, newmapintersectionpoint);
                                            }
                                            last = 2;
                                            i = 2;
                                            paths.Add(tmp.NameOfNode + "2");
                                        }
                                        else if (upleftsquare.IsIn(point) && uprightsquare.IsIn(point) && !lowleftsquare.IsIn(point))
                                        {

                                            var newmapIntersectionPoint = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(ll, id, geometry, points, p, newmapIntersectionPoint);
                                            i = 5;

                                            paths.Add(tmp.NameOfNode + "1");
                                            last = 1;
                                        }
                                        else if (lowrightsquare.IsIn(point) && uprightsquare.IsIn(point) && !lowleftsquare.IsIn(point))
                                        {
                                            var newmapIntersectionPoint = AdjacentSquareVertical(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(ll, id, geometry, points, p, newmapIntersectionPoint);

                                            i = 6;

                                            paths.Add(tmp.NameOfNode + "3");
                                            last = 3;
                                        }
                                        else if (lowleftsquare.IsIn(point) && upleftsquare.IsIn(point) && uprightsquare.IsIn(point) && lowrightsquare.IsIn(point))
                                        {
                                            i = 8;
                                            AddingPointToListMapPoints(points, p);
                                        }
                                        else if (lowrightsquare.IsIn(point) && lowleftsquare.IsIn(point))
                                        {
                                            i = 7;
                                            AddingPointToListMapPoints(points, p);
                                        }
                                        else if (lowleftsquare.IsIn(point) && upleftsquare.IsIn(point))
                                        {
                                            i = 4;
                                            AddingPointToListMapPoints(points, p);
                                        }
                                    }
                                    else if (last == 1)
                                    {
                                        //Внутри левого верхнего квадрата
                                        if (upleftsquare.IsIn(point) && !lowleftsquare.IsIn(point) && !uprightsquare.IsIn(point))
                                        {
                                            last = 1;
                                            AddingPointToListMapPoints(points, p);
                                            continue;
                                        }
                                        //Внутри левого нижнего квадрата
                                        else if (lowleftsquare.IsIn(point) && !upleftsquare.IsIn(point) && !lowrightsquare.IsIn(point))
                                        {
                                            var newmapIntersectionPoint = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(ul, id, geometry, points, p, newmapIntersectionPoint);

                                            i = 0;
                                            last = 0;
                                            paths.Add(tmp.NameOfNode + "0");
                                        }
                                        //внутри правого верхнего квадрата
                                        else if (uprightsquare.IsIn(point) && !upleftsquare.IsIn(point) && !lowrightsquare.IsIn(point))
                                        {
                                            var newmapIntersectionPoint = AdjacentSquareVertical(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(ul, id, geometry, points, p, newmapIntersectionPoint);

                                            i = 2;
                                            last = 2;
                                            paths.Add(tmp.NameOfNode + "2");
                                        }
                                        //внутри правого нижнего квадрата
                                        else if (lowrightsquare.IsIn(point) && !lowleftsquare.IsIn(point) && !uprightsquare.IsIn(point))
                                        {
                                            var newmappoint = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item1;
                                            var line = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item2;
                                            //Пересечение через левый нижний квадрат
                                            if (lowleftsquare.UpLeft.X <= newmappoint.X && lowleftsquare.UpRight.X > newmappoint.X)
                                            {
                                                Line line2 = new Line(lowleftsquare.UpRight, lowleftsquare.LowRight);

                                                var intersectionpoint = new Point(line.GetIntersectionPoint(line2));
                                                var newmapintersectionpoint = new MapPoint { X = intersectionpoint.X, Y = intersectionpoint.Y, Id = id, Weight = points[points.Count - 1].Weight };
                                                AddingPointToListNoAdjacentSquare(ul, ll, id, geometry, points, p, newmappoint, newmapintersectionpoint);

                                                paths.Add(tmp.NameOfNode + "0");
                                            }
                                            //Пересечение правый верхний квадрат
                                            else if (uprightsquare.LowLeft.X < newmappoint.X && uprightsquare.LowRight.X >= newmappoint.X)
                                            {
                                                Line line2 = new Line(uprightsquare.UpLeft, uprightsquare.LowLeft);
                                                var intersectionpoint = new Point(line.GetIntersectionPoint(line2));
                                                var newmapintersectionpoint = new MapPoint { X = intersectionpoint.X, Y = intersectionpoint.Y, Id = id, Weight = points[points.Count - 1].Weight };

                                                AddingPointToListNoAdjacentSquare(ul, ur, id, geometry, points, p, newmappoint, newmapintersectionpoint);

                                                paths.Add(tmp.NameOfNode + "2");

                                            }
                                            //пересечение по диагонали
                                            else
                                            {
                                                Line line2 = new Line(lowrightsquare.LowLeft, upleftsquare.UpRight);
                                                var intersectionpoint = new Point(line.GetIntersectionPoint(line2));
                                                var newmapintersectionpoint = new MapPoint { X = intersectionpoint.X, Y = intersectionpoint.Y, Id = id, Weight = points[points.Count - 1].Weight };

                                                AddingPointToListAdjacentSquare(ul, id, geometry, points, p, newmapintersectionpoint);
                                            }
                                            i = 3;
                                            last = 3;
                                            paths.Add(tmp.NameOfNode + "3");
                                        }
                                        else if (uprightsquare.IsIn(point) && lowrightsquare.IsIn(point) && !upleftsquare.IsIn(point))
                                        {
                                            var newmapIntersectionPoint = AdjacentSquareVertical(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(ul, id, geometry, points, p, newmapIntersectionPoint);

                                            i = 6;
                                            last = 2;
                                            paths.Add(tmp.NameOfNode + "2");
                                        }
                                        else if (lowleftsquare.IsIn(point) && lowrightsquare.IsIn(point) && !upleftsquare.IsIn(point))
                                        {
                                            var newmapIntersectionPoint = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(ul, id, geometry, points, p, newmapIntersectionPoint);

                                            i = 7;
                                            last = 0;
                                            paths.Add(tmp.NameOfNode + "0");
                                        }
                                        else if (lowleftsquare.IsIn(point) && upleftsquare.IsIn(point) && uprightsquare.IsIn(point) && lowrightsquare.IsIn(point))
                                        {
                                            i = 8;
                                            AddingPointToListMapPoints(points, p);
                                        }
                                        else if (upleftsquare.IsIn(point) && lowleftsquare.IsIn(point))
                                        {
                                            i = 4;
                                            AddingPointToListMapPoints(points, p);
                                        }
                                        else if (uprightsquare.IsIn(point) && upleftsquare.IsIn(point))
                                        {
                                            i = 5;;
                                            AddingPointToListMapPoints(points, p);
                                        }
                                    }
                                    else if (last == 2)
                                    {
                                        //Нахождение в правом верхнем квадрате
                                        if (uprightsquare.IsIn(point) && !upleftsquare.IsIn(point) && !lowrightsquare.IsIn(point))
                                        {
                                            last = 2;
                                            AddingPointToListMapPoints(points, p);
                                            continue;
                                        }
                                        //Перемещение в левый верхний квадрат
                                        else if (upleftsquare.IsIn(point) && !uprightsquare.IsIn(point) && !lowleftsquare.IsIn(point))
                                        {
                                            var newmapIntersectionPoint = AdjacentSquareVertical(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(ur, id, geometry, points, p, newmapIntersectionPoint);

                                            i = 1;
                                            last = 1;
                                            paths.Add(tmp.NameOfNode + "1");
                                        }
                                        //Перемещение в правый нижний квадрат
                                        else if (lowrightsquare.IsIn(point) && !uprightsquare.IsIn(point) && !lowleftsquare.IsIn(point))
                                        {
                                            var newmapIntersectionPoint = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(ur, id, geometry, points, p, newmapIntersectionPoint);

                                            i = 3;
                                            last = 3;
                                            paths.Add(tmp.NameOfNode + "3");
                                        }
                                        //Перемещение в левый нижний квадрат
                                        else if (lowleftsquare.IsIn(point) && !upleftsquare.IsIn(point) && !lowrightsquare.IsIn(point))
                                        {
                                            var newmappoint = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item1;
                                            var line = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item2;
                                            //Пересечение через левый верхний квадрат
                                            if (lowleftsquare.UpLeft.X <= newmappoint.X && lowleftsquare.UpRight.X > newmappoint.X)
                                            {
                                                Line line2 = new Line(lowrightsquare.UpLeft, lowrightsquare.LowLeft);
                                                var intersectionpoint = new Point(line.GetIntersectionPoint(line2));
                                                var newmapintersectionpoint = new MapPoint { X = intersectionpoint.X, Y = intersectionpoint.Y, Id = id, Weight = points[points.Count - 1].Weight };

                                                AddingPointToListNoAdjacentSquare(ur, ul, id, geometry, points, p, newmappoint, newmapintersectionpoint);

                                                paths.Add(tmp.NameOfNode + "1");
                                            }
                                            //Пересечение через правый нижний квадрат
                                            else if (uprightsquare.LowLeft.X < newmappoint.X && uprightsquare.LowRight.X >= newmappoint.X)
                                            {
                                                Line line2 = new Line(upleftsquare.UpRight, upleftsquare.LowRight);
                                                var intersectionpoint = new Point(line.GetIntersectionPoint(line2));
                                                var newmapintersectionpoint = new MapPoint { X = intersectionpoint.X, Y = intersectionpoint.Y, Id = id, Weight = points[points.Count - 1].Weight };

                                                AddingPointToListNoAdjacentSquare(ur, lr, id, geometry, points, p, newmappoint, newmapintersectionpoint);

                                                paths.Add(tmp.NameOfNode + "3");

                                            }
                                            //Пересечение по диагонали
                                            else
                                            {
                                                Line line2 = new Line(lowrightsquare.LowLeft, upleftsquare.UpRight);
                                                var intersectionpoint = new Point(line.GetIntersectionPoint(line2));
                                                var newmapintersectionpoint = new MapPoint { X = intersectionpoint.X, Y = intersectionpoint.Y, Id = id, Weight = points[points.Count - 1].Weight };

                                                AddingPointToListAdjacentSquare(ur, id, geometry, points, p, newmapintersectionpoint);
                                            }
                                            i = 0;
                                            last = 0;
                                            paths.Add(tmp.NameOfNode + "0");
                                        }
                                        else if (lowleftsquare.IsIn(point) && upleftsquare.IsIn(point) && !uprightsquare.IsIn(point))
                                        {
                                            var newmapIntersectionPoint = AdjacentSquareVertical(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(ur, id, geometry, points, p, newmapIntersectionPoint);

                                            last = 1;
                                            i = 4;

                                            paths.Add(tmp.NameOfNode + "1");
                                        }
                                        else if (lowleftsquare.IsIn(point) && lowrightsquare.IsIn(point) && !uprightsquare.IsIn(point))
                                        {
                                            var newmapIntersectionPoint = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(ur, id, geometry, points, p, newmapIntersectionPoint);

                                            last = 3;
                                            i = 7;

                                            paths.Add(tmp.NameOfNode + "3");
                                        }
                                        else if (lowleftsquare.IsIn(point) && upleftsquare.IsIn(point) && uprightsquare.IsIn(point) && lowrightsquare.IsIn(point))
                                        {
                                            i = 8;
                                            AddingPointToListMapPoints(points, p);
                                        }
                                        else if (upleftsquare.IsIn(point) && uprightsquare.IsIn(point))
                                        {
                                            i = 5;
                                            AddingPointToListMapPoints(points, p);
                                        }
                                        else if (uprightsquare.IsIn(point) && lowrightsquare.IsIn(point))
                                        {
                                            i = 6;
                                            AddingPointToListMapPoints(points, p);
                                        }
                                    }
                                    else if (last == 3)
                                    {
                                        //Остаемся в правом нижнем квадрате
                                        if (lowrightsquare.IsIn(point) && !lowleftsquare.IsIn(point) && !uprightsquare.IsIn(point))
                                        {
                                            last = 3;
                                            AddingPointToListMapPoints(points, p);
                                            continue;
                                        }
                                        //Перемещаемся в левый нижний квадрат
                                        else if (lowleftsquare.IsIn(point) && !upleftsquare.IsIn(point) && !lowrightsquare.IsIn(point))
                                        {
                                            var newmapIntersectionPoint = AdjacentSquareVertical(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(lr, id, geometry, points, p, newmapIntersectionPoint);

                                            i = 0;
                                            last = 0;

                                            paths.Add(tmp.NameOfNode + "0");
                                        }
                                        //Перемещаемся в правый верхний квадрат
                                        else if (uprightsquare.IsIn(point) && !upleftsquare.IsIn(point) && !lowrightsquare.IsIn(point))
                                        {
                                            var newmapIntersectionPoint = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(lr, id, geometry, points, p, newmapIntersectionPoint);

                                            i = 2;
                                            last = 2;
                                            paths.Add(tmp.NameOfNode + "2");
                                        }
                                        //Перемещаемся в левый верхний квадрат
                                        else if (upleftsquare.IsIn(point) && !lowleftsquare.IsIn(point) && !uprightsquare.IsIn(point))
                                        {
                                            var newmappoint = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item1;
                                            var line = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item2;
                                            //Перемещаемся через правый верхний квадрат
                                            if (uprightsquare.LowLeft.X < newmappoint.X && uprightsquare.LowRight.X >= newmappoint.X)
                                            {
                                                Line line2 = new Line(lowleftsquare.UpRight, lowleftsquare.LowRight);
                                                var intersectionpoint = new Point(line.GetIntersectionPoint(line2));
                                                var newmapintersectionpoint = new MapPoint { X = intersectionpoint.X, Y = intersectionpoint.Y, Id = id, Weight = points[points.Count - 1].Weight };

                                                AddingPointToListNoAdjacentSquare(lr, ur, id, geometry, points, p, newmappoint, newmapintersectionpoint);

                                                paths.Add(tmp.NameOfNode + "2");
                                            }
                                            //Перемещаемся через левый нижний квадрат
                                            else if (lowleftsquare.UpLeft.X <= newmappoint.X && lowleftsquare.UpRight.X > newmappoint.X)
                                            {
                                                Line line2 = new Line(uprightsquare.UpLeft, uprightsquare.LowLeft);
                                                var intersectionpoint = new Point(line.GetIntersectionPoint(line2));
                                                var newmapintersectionpoint = new MapPoint { X = intersectionpoint.X, Y = intersectionpoint.Y, Id = id, Weight = points[points.Count - 1].Weight };

                                                AddingPointToListNoAdjacentSquare(lr, ll, id, geometry, points, p, newmappoint, newmapintersectionpoint);

                                                paths.Add(tmp.NameOfNode + "0");
                                            }
                                            //Перемещаемся по диагонали
                                            else
                                            {
                                                Line line2 = new Line(lowrightsquare.LowLeft, upleftsquare.UpRight);
                                                var intersectionpoint = new Point(line.GetIntersectionPoint(line2));
                                                var newmapintersectionpoint = new MapPoint { X = intersectionpoint.X, Y = intersectionpoint.Y, Id = id, Weight = points[points.Count - 1].Weight };

                                                AddingPointToListAdjacentSquare(lr, id, geometry, points, p, newmapintersectionpoint);
                                            }

                                            i = 1;
                                            last = 1;

                                            paths.Add(tmp.NameOfNode + "1");
                                        }
                                        else if (lowleftsquare.IsIn(point) && upleftsquare.IsIn(point) && !lowrightsquare.IsIn(point))
                                        {
                                            var newmapIntersectionPoint = AdjacentSquareVertical(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(lr, id, geometry, points, p, newmapIntersectionPoint);

                                            i = 4;
                                            last = 0;

                                            paths.Add(tmp.NameOfNode + "0");
                                        }
                                        else if (uprightsquare.IsIn(point) && upleftsquare.IsIn(point) && !lowrightsquare.IsIn(point))
                                        {
                                            var newmapIntersectionPoint = AdjacentSquareHorizontal(lowleftsquare, id, points, p).Item1;

                                            AddingPointToListAdjacentSquare(lr, id, geometry, points, p, newmapIntersectionPoint);

                                            i = 5;
                                            last = 2;
                                            paths.Add(tmp.NameOfNode + "2");
                                        }
                                        else if (lowleftsquare.IsIn(point) && upleftsquare.IsIn(point) && uprightsquare.IsIn(point) && lowrightsquare.IsIn(point))
                                        {
                                            i = 8;
                                            AddingPointToListMapPoints(points, p);
                                        }
                                        else if (uprightsquare.IsIn(point) && lowrightsquare.IsIn(point))
                                        {
                                            i = 6;
                                            AddingPointToListMapPoints(points, p);
                                        }
                                        else if (lowrightsquare.IsIn(point) && lowleftsquare.IsIn(point))
                                        {
                                            i = 7;
                                            AddingPointToListMapPoints(points, p);
                                        }
                                    }
                                }
                            }

                            int index = Root.items.Find(t => t.Id == id).Path.IndexOf(tmp.NameOfNode);
                            Root.items.Find(t => t.Id == id).Path.RemoveAt(index);
                            Root.items.Find(t => t.Id == id).Path.InsertRange(index, new List<string>(paths));
                            paths.Clear();

                            if (last == 0)
                            {
                                ll.items.Add(new MapObjItem { Geometry = geometry, Id = id, Points = new List<MapPoint>(points) });
                            }
                            else if (last == 1)
                            {
                                ul.items.Add(new MapObjItem { Geometry = geometry, Id = id, Points = new List<MapPoint>(points) });
                            }
                            else if (last == 2)
                            {
                                ur.items.Add(new MapObjItem { Geometry = geometry, Id = id, Points = new List<MapPoint>(points) });
                            }
                            else if (last == 3)
                            {
                                lr.items.Add(new MapObjItem { Geometry = geometry, Id = id, Points = new List<MapPoint>(points) });
                            }
                        }

                        tmp.DownLeft = ll;
                        tmp.UpLeft = ul;
                        tmp.UpRight = ur;
                        tmp.DownRight = lr;

                        q.Enqueue(ll);
                        q.Enqueue(ul);
                        q.Enqueue(ur);
                        q.Enqueue(lr);

                        Count += 4;
                    }
                }
            }
        }

        private static void AddingPointToListNoAdjacentSquare(Node sq1, Node sq2, int id, GeometryType geometry, List<MapPoint> points, MapPoint p, MapPoint newmappoint, MapPoint newmapintersectionpoint)
        {
            AddingPointToListMapPoints(points, new MapPoint(newmappoint));
            //points.Add(new MapPoint(newmappoint));
            sq1.items.Add(new MapObjItem { Geometry = geometry, Id = id, Points = new List<MapPoint>(points) });
            points.Clear();

            AddingPointToListMapPoints(points, new MapPoint(newmappoint));
            //points.Add(new MapPoint(newmappoint));
            AddingPointToListMapPoints(points, new MapPoint(newmapintersectionpoint));
            //points.Add(new MapPoint(newmapintersectionpoint));
            sq2.items.Add(new MapObjItem { Geometry = geometry, Id = id, Points = new List<MapPoint>(points) });

            points.Clear();

            AddingPointToListMapPoints(points, new MapPoint(newmapintersectionpoint));
            //points.Add(new MapPoint(newmapintersectionpoint));
            AddingPointToListMapPoints(points, new MapPoint(p));
            //points.Add(new MapPoint(p));
        }

        private static (MapPoint, Line) AdjacentSquareVertical(Square sq, int id, List<MapPoint> points, MapPoint p)
        {
            Point k = new Point(points[points.Count - 1].X, points[points.Count - 1].Y);
            Line line = new Line(p, k);
            Line line1 = new Line(sq.LowRight, sq.UpRight);
            var newpoint = line.GetIntersectionPoint(line1);
            var newmappoint = new MapPoint { X = newpoint.X, Y = newpoint.Y, Id = id, Weight = points[points.Count - 1].Weight };
            return (newmappoint, line);
        }

        private static void AddingPointToListAdjacentSquare(Node sq, int id, GeometryType geometry, List<MapPoint> points, MapPoint p, MapPoint newmappoint)
        {
            AddingPointToListMapPoints(points, new MapPoint(newmappoint));
            //points.Add(new MapPoint(newmappoint));
            sq.items.Add(new MapObjItem { Geometry = geometry, Id = id, Points = new List<MapPoint>(points) });

            points.Clear();

            AddingPointToListMapPoints(points, new MapPoint(newmappoint));
            //points.Add(new MapPoint(newmappoint));
            AddingPointToListMapPoints(points, new MapPoint(p));
            //points.Add(new MapPoint(p));
        }

        private static (MapPoint, Line) AdjacentSquareHorizontal(Square sq, int id, List<MapPoint> points, MapPoint p)
        {
            Point k = new Point(points[points.Count - 1].X, points[points.Count - 1].Y);
            Line line = new Line(p, k);
            Line line1 = new Line(sq.UpLeft, sq.UpRight);
            var newpoint = line.GetIntersectionPoint(line1);
            var newmappoint = new MapPoint { X = newpoint.X, Y = newpoint.Y, Id = id, Weight = points[points.Count - 1].Weight };
            return (newmappoint, line);
        }

        /// <summary>
        /// Maximum degree SubSquares of Tree
        /// </summary>
        /// <returns></returns>
        public int HeightOfTree()
        {
            int cnt = 0;
            if (Root != null)
            {
                cnt = 1;
                Queue<Node> q = new Queue<Node>();
                q.Enqueue(Root);
                while (q.Count > 0)
                {
                    Node node = q.Dequeue();
                    if (node.DownLeft != null)
                    {
                        q.Enqueue(node.UpLeft); q.Enqueue(node.UpRight);
                        q.Enqueue(node.DownLeft); q.Enqueue(node.DownRight);
                    }
                    cnt = Math.Max(node.Level, cnt);
                }
            }
            return cnt;
        }
        /// <summary>
        /// Count of SubSquares of Tree
        /// </summary>
        /// <returns></returns>
        public int CountOfSubSquares()
        {
            return Count;
        }
        #endregion

        /// <summary>
        /// Filling Container Of Nine Intersections for Node
        /// </summary>
        /// <param name="node"></param>
        public void FillingContainerOfNineIntersections(Node node)
        {
            if (node.NameOfNode == "*021")
            {
                int a = 1;
            }
            if(node.container==null)
            {
                node.container = new ContainerOfIntersections();
            }
            foreach (var obj in node.items)
            {
                node.container.Add(obj);
            }
        }

        /// <summary>
        /// Deleting Similar Points
        /// </summary>
        public static void AddingPointToListMapPoints (List<MapPoint> list, MapPoint p)
        {
            int count = list.Count;
            if (count == 0)
            {
                list.Add(p);
            }
            else if (Math.Abs(list[count-1].X-p.X) > double.Epsilon || Math.Abs(list[count-1].Y - p.Y) > double.Epsilon)
            {
                list.Add(p);
            }
        }
    }
}