using System.Collections.Generic;
using GeomObjectsLib;
using MapDataLib;

namespace GridLib
{
    public class Node
    {

        public string NameOfNode { get; internal set; }
        /// <summary>
        /// Размер ячейки
        /// </summary>
        public double Size { get; internal set; }

        /// <summary>
        /// Область определения ячейки
        /// </summary>
        public Square CellSquare = new Square();
        
        /// <summary>
        /// Список объектов
        /// </summary>
        public List<MapObjItem> items = new List<MapObjItem>();

        /// <summary>
        /// Узел родитель
        /// </summary>
        public Node Parent { get; internal set; }

        /// <summary>
        /// Левый верхний квадрат после разбиения
        /// </summary>
        public Node UpLeft { get; internal set; }
        /// <summary>
        /// Правый верхний квадрат после разбиения
        /// </summary>
        public Node UpRight { get; internal set; }
        /// <summary>
        /// Левый нижний квадрат после разбиения
        /// </summary>
        public Node DownLeft { get; internal set; }
        /// <summary>
        /// Правый нижний квадрат после разбиения
        /// </summary>
        public Node DownRight { get; internal set; }
        
        /// <summary>
        /// Уровень вложенности вершины
        /// </summary>
        public int Level { get; internal set; }
        /// <summary>
        /// Container for 9 intersections
        /// </summary>
        public ContainerOfIntersections container;

        /// <summary>
        /// словарь: идентификатор объекта - сколько кусочков есть
        /// </summary>
        public Dictionary<int, int> keys = new Dictionary<int, int>();

        public Node(Square sq)
        {
            Parent = null;
            Level = 0;
            CellSquare = sq;
            Size = CellSquare.Side;
        }
        public Node(Node parent, Square sq, string name)
        {
            this.Parent = parent;
            this.Level = parent.Level + 1;
            this.NameOfNode = parent.NameOfNode + name;
            this.CellSquare = sq;
            this.Size = CellSquare.Side;
        }
        public void AddingInDictionary()
        {
            foreach (var i in items)
            {
                if (!keys.ContainsKey(i.Id))
                {
                    keys.Add(i.Id, 1);
                }
                else 
                {
                    keys[i.Id]++;
                }
            }
        }
    }
}
