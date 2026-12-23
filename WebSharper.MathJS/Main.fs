// $begin{copyright}
//
// This file is part of WebSharper
//
// Copyright (c) 2008-2026 IntelliFactory
//
// Licensed under the Apache License, Version 2.0 (the "License"); you
// may not use this file except in compliance with the License.  You may
// obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or
// implied.  See the License for the specific language governing
// permissions and limitations under the License.
//
// $end{copyright}
namespace WebSharper.MathJS

open WebSharper
open WebSharper.InterfaceGenerator

module Definition =
    open System.Numerics

    let importFromMathJS name c =
        c
        |> Import name "mathjs"

    /// A constructor of a class that mathjs exports but its typings do not: TypeScript does not allow importing it by name
    let viaModule name args c =
        c
        |> Import "*" "mathjs"
        |> WithInline ("new ($import as any)." + name + "(" + args + ")")

    let (=!>) n f =
        n => f
        |> Import n "mathjs"

    let (=?!) n f =
        n =? f
        |> Import n "mathjs"

    let Vector = !| T<float>

    let Matrix = !| Vector

    /// A fraction.js fraction (fraction.js 5 is bigint based), as returned by
    /// `Math.Fraction`. `N`/`D`/`S` are JS `bigint` values.
    let Fraction =
        Class "Fraction"
        |> importFromMathJS "Fraction"
        |+> Instance [
            "s" =? T<bigint>
            "n" =? T<bigint>
            "d" =? T<bigint>

            "abs" => T<unit> ^-> TSelf
            "neg" => T<unit> ^-> TSelf
            "add" => TSelf ^-> TSelf
            "sub" => TSelf ^-> TSelf
            "mul" => TSelf ^-> TSelf
            "div" => TSelf ^-> TSelf
            "mod" => TSelf ^-> TSelf
            "gcd" => TSelf ^-> TSelf
            "lcm" => TSelf ^-> TSelf
            "inverse" => T<unit> ^-> TSelf
            "pow" => T<int> ^-> TSelf
            "log" => T<float> ^-> TSelf
            "ceil" => T<unit> ^-> TSelf
            "floor" => T<unit> ^-> TSelf
            "round" => T<unit> ^-> TSelf
            "roundTo" => T<int> ^-> TSelf
            "simplify" => !? T<float> ^-> TSelf
            "clone" => T<unit> ^-> TSelf
            "equals" => TSelf ^-> T<bool>
            "lt" => TSelf ^-> T<bool>
            "lte" => TSelf ^-> T<bool>
            "gt" => TSelf ^-> T<bool>
            "gte" => TSelf ^-> T<bool>
            "compare" => TSelf ^-> T<int>
            "divisible" => TSelf ^-> T<bool>
            "valueOf" => T<unit> ^-> T<obj>
            "toString" => T<unit> ^-> T<string>
            "toFraction" => !? T<bool> ^-> T<string>
            "toLatex" => !? T<obj> ^-> T<string>
            "toContinued" => T<unit> ^-> !| T<int>
            "toJSON" => T<unit> ^-> T<string>
        ]

    let BaseNumber =
        Class "MathNumber"
        |+> Instance [
            Constructor Vector?a
            |> WithInline "$a"

            Constructor Matrix?a
            |> WithInline "$a"

            Constructor Fraction?a
            |> WithInline "$a"

            Constructor T<float>?a
            |> WithInline "$a"

            Constructor T<float32>?a
            |> WithInline "$a"

            Constructor T<bigint>?a
            |> WithInline "$a"

            Constructor T<Complex>?a
            |> WithInline "$a"

            Constructor T<string>?a
            |> WithInline "$a"

            Constructor T<bool>?a
            |> WithInline "$a"

            Constructor T<int8>?a
            |> WithInline "$a"

            Constructor T<int16>?a
            |> WithInline "$a"

            Constructor T<int32>?a
            |> WithInline "$a"

            Constructor T<int64>?a
            |> WithInline "$a"

            Constructor T<uint8>?a
            |> WithInline "$a"

            Constructor T<uint16>?a
            |> WithInline "$a"

            Constructor T<uint32>?a
            |> WithInline "$a"

            Constructor T<uint64>?a
            |> WithInline "$a"
        ]

    let UnitJSON =
        Class "UnitJSON"
        |+> Pattern.RequiredFields [
            "value", T<float> + T<int>
            "unit", T<string>            
        ]
        |+> Pattern.OptionalFields [
            "mathjs", T<string>
            "fixPrefix", T<bool>
        ]

    let BaseUnit = 
        Pattern.Config "BaseUnit" {
            Required = [
                "dimensions", !|T<float>
                "key", T<string>
            ]
            Optional = []
        }

    let UnitComponent =
        let ComponentUnit =
            Pattern.Config "ComponentUnit" {
                Required = [
                    "name", T<string>
                    "base", T<string> 
                    "prefixes", T<obj>
                    "value", T<float>
                    "offset", T<float>
                    "dimensions", !|T<float>
                ]
                Optional = []
            }

        Pattern.Config "UnitComponent" {
            Required = [
                "power", T<int>
                "prefix", T<string>
                "unit", ComponentUnit.Type
            ]
            Optional = []
        }
        |=> Nested [ComponentUnit]

    let Unit =
        Class "MathUnit"
        |> importFromMathJS "Unit"
        |=> Inherits BaseNumber
        |+> Instance [
            Constructor (T<string> + (BaseNumber * T<string>))

            "units" =? !|UnitComponent

            "dimensions" =? !|T<float>

            "value" =? T<float>

            "fixPrefix" =? T<bool>

            "skipAutomaticSimplification" =? T<bool>

            "valueOf" =? T<string>

            "clone" =? TSelf

            "_isDerived" =? T<bool>

            "hasBase" => !?(BaseUnit + T<string>) ^-> T<bool>

            "equalBase" => T<bool>

            "equals" => TSelf ^-> T<bool>

            "multiply" => TSelf ^-> TSelf

            "divide" => TSelf ^-> (TSelf + T<float>)

            "pow" => T<float> ^-> TSelf

            "abs" => T<float> ^-> TSelf

            "to" => (TSelf + T<string>) ^-> TSelf

            "toBest" => !? (T<string> + !| (T<string> + TSelf)) * !? T<obj> ^-> TSelf

            "toNumber" => TSelf ^-> T<float>

            "toNumeric" => (TSelf ^-> T<float>) + (T<string> ^-> T<float>)

            "toSI" => T<unit> ^-> TSelf

            "toString" => T<unit> ^-> T<string>

            "toJSON" => T<unit> ^-> T<obj>

            "formatUnits" => T<unit> ^-> T<string>

            "format" => T<obj> ^-> T<string>

            "simplify" => T<obj> ^-> TSelf

            "splitUnit" => T<obj> ^-> !|TSelf
        ]
        |+> Static [
            "fromJSON" => UnitJSON ^-> TSelf
            "isValuelessUnit" => T<string> ^-> T<bool>
            "parse" => T<string> ^-> TSelf
            "PREFIXES" => T<obj>
            "BASE_DIMENSIONS" => !|T<string>
            "BASE_UNITS" => T<obj>
            "UNIT_SYSTEMS" => T<obj>
            "UNITS" => T<obj>

            "isValidAlpha" => T<string>?c ^-> T<bool>

            "createUnit" => (T<string> + T<obj>)?obj * !?T<obj>?option ^-> T<obj>

            "createUnitSingle" =>T<string>?name * (T<string> + T<obj> + TSelf)?definition ^-> T<obj>

            "getUnitSystem" => T<unit> ^-> T<string>
            "setUnitSystem" => T<string>?name ^-> T<unit>
        ]

    let Polar =
        Pattern.Config "polar" {
            Required = [
                "r", BaseNumber.Type
                "phi", BaseNumber.Type
            ]
            Optional = []
        }

    let Complex =
        Class "complex"
        |> importFromMathJS "Complex"
        |+> Static [
            "fromJson" => T<string> ^-> TSelf
            "fromPolar" => (BaseNumber.Type + T<float> + T<bigint> + Fraction.Type) * (BaseNumber.Type + T<float> + T<bigint> + Fraction.Type) ^-> TSelf
            "compare" => TSelf * TSelf ^-> T<int>
        ]
        |+> Instance [
            "re" =@ BaseNumber
            "im" =@ BaseNumber

            "clone" => T<unit> ^-> TSelf
            "equals" => TSelf ^-> T<bool>
            "neg" => T<unit> ^-> TSelf
            "conjugate" => T<unit> ^-> TSelf
            "inverse" => T<unit> ^-> TSelf
            "toVector" => T<unit> ^-> Vector
            "toJSON" => T<unit> ^-> T<string>
            "toPolar" => T<unit> ^-> Polar
            "toString" => T<unit> ^-> T<string>
            "format" => !? T<int> ^-> T<string>

        ]

    let AllValues = 
        [|
            BaseNumber.Type
            T<bigint>
            T<float>
            T<decimal>
            T<int>
            Unit.Type
            Fraction.Type
            Complex.Type
            T<Complex>
        |]
        |> List.ofArray

    let Matrices = 
        [|
            BaseNumber.Type
        |]
        |> List.ofArray

    let ComplexAndNumber =
        [
            BaseNumber.Type
            T<float>
            T<decimal>
            T<int>
            T<bigint>
            T<Complex>
            Fraction.Type
            Complex.Type
        ]

    let Numbers = 
        [|
            BaseNumber.Type
            T<float>
            T<decimal>
            T<int>
            T<bigint>
            Unit.Type
            Fraction.Type
            Complex.Type
            T<Complex>
        |]
        |> List.ofArray
        
    /// Combinations accepted by the low-level `*Scalar` helpers.
    let ScalarValues =
        [
            BaseNumber.Type
            T<float>
            T<decimal>
            T<int>
            T<bigint>
            Fraction.Type
            Complex.Type
            T<Complex>
            T<bool>
        ]

    /// Values accepted by `Math.Num`, `Math.Den` and `Math.Bernoulli`.
    let FractionValues =
        [
            T<float>
            T<bigint>
            BaseNumber.Type
            Fraction.Type
        ]

    let WithTypes values f =
        List.map f values
        |> List.reduce (fun l r -> l + r)

    let Scope
        = T<obj>

    let Expression
        = T<string>

    let Config =
        Pattern.Config "config" {
            Required = []
            Optional =
                [
                    "relTol", T<float>
                    "absTol", T<float>
                    "epsilon", T<float>
                    "matrix", T<string>
                    "number", T<string>
                    "numberFallback", T<string>
                    "precision", T<float>
                    "predictable", T<bool>
                    "randomSeed", T<string>
                ]
        }

    let Options =
        Pattern.Config "options" {
            Required = []
            Optional =
                [
                    "override", T<bool>
                    "silent", T<bool>
                    "wrap", T<bool>
                ]
        }

    let DerivativeOption =
        Pattern.Config "DerivativeOption" {
            Required = []
            Optional = 
                [
                    ("simplify", T<bool>)
                ]
        }

    let Chain =
        Class "Chain"
        |> importFromMathJS "Chain"
        |> WithTSType "any" // not in the typings of mathjs

    let Parser =
        Class "Parser"
        |> importFromMathJS "Parser"
        |+> Instance [
            "clear" => T<unit> ^-> T<unit>
            "evaluate" => T<string> ^-> BaseNumber
            "get" => T<string> ^-> BaseNumber + T<JavaScript.Function>
            "getAll" => T<unit> ^-> T<obj>
            "getAllAsMap" => T<unit> ^-> T<obj>
            "remove" => T<string> ^-> T<unit>
            "set" => T<string> * BaseNumber ^-> T<unit>
        ]

    let AccessorNode            = Class "AccessorNode"            |> importFromMathJS "AccessorNode"
    let ArrayNode               = Class "ArrayNode"               |> importFromMathJS "ArrayNode"
    let AssignmentNode          = Class "AssignmentNode"          |> importFromMathJS "AssignmentNode"
    let BlockNode               = Class "BlockNode"               |> importFromMathJS "BlockNode"
    let ConditionalNode         = Class "ConditionalNode"         |> importFromMathJS "ConditionalNode"
    let ConstantNode            = Class "ConstantNode"            |> importFromMathJS "ConstantNode"
    let FunctionAssignmentNode  = Class "FunctionAssignmentNode"  |> importFromMathJS "FunctionAssignmentNode"
    let FunctionNode            = Class "FunctionNode"            |> importFromMathJS "FunctionNode"
    let IndexNode               = Class "IndexNode"               |> importFromMathJS "IndexNode"
    let ObjectNode              = Class "ObjectNode"              |> importFromMathJS "ObjectNode"
    let OperatorNode            = Class "OperatorNode"            |> importFromMathJS "OperatorNode"
    let ParenthesisNode         = Class "ParenthesisNode"         |> importFromMathJS "ParenthesisNode"
    let RangeNode               = Class "RangeNode"               |> importFromMathJS "RangeNode"
    let RelationalNode          = Class "RelationalNode"          |> importFromMathJS "RelationalNode"
    let SymbolNode              = Class "SymbolNode"              |> importFromMathJS "SymbolNode"

    let ParenthesisOptions =
        Pattern.EnumStrings "ParenthesisOptions" [
            "keep"
            "auto"
            "all"
        ]

    let ImplicitOptions =
        Pattern.EnumStrings "ImplicitOptions" [
            "hide"
            "show"
        ]

    let OutputOptions =
        Pattern.Config "HtmlOptions" {
            Required = []
            Optional = [
                "parenthesis", ParenthesisOptions.Type
                "handler", T<JavaScript.Function>
                "implicit", ImplicitOptions.Type
            ]
        }

    let Node =
        Class "Node"
        |> importFromMathJS "Node"
        |> WithTSType "any" // not in the typings of mathjs
        |+> Instance [
            "clone" => T<unit> ^-> TSelf

            "cloneDeep" => T<unit> ^-> TSelf

            "compile" => T<unit> ^-> T<obj>

            "evaluate" => !? Scope ^-> BaseNumber

            "equals" => TSelf ^-> T<bool>

            "filter" => T<JavaScript.Function> ^-> !| TSelf

            "forEach" => T<JavaScript.Function> ^-> !| TSelf

            "map" => T<JavaScript.Function> ^-> !| TSelf

            "toHtml" => (T<unit> + OutputOptions.Type) ^-> T<string>

            "toString" => (T<unit> + OutputOptions.Type) ^-> T<string>

            "toTex" => (T<unit> + OutputOptions.Type) ^-> T<string>

            "transform" => T<JavaScript.Function> ^-> TSelf

            "traverse" => T<JavaScript.Function> ^-> T<unit>

            "comment" =? T<string>

            "isNode" =? T<bool>

            "type" =? T<string>
        ]

    let NullValue = Pattern.EnumInlines "NullValue" [ ("null", "null") ]

    let NaNValue = Pattern.EnumInlines "NaNValue" [ ("naN", "NaN") ]

    AccessorNode
        |=> Inherits Node
        |+> Instance [
            Constructor (Node * IndexNode)

            "object" =? Node
            "index" =? IndexNode
            "name" =? T<string>
        ]
        |> ignore

    ArrayNode
        |=> Inherits Node
        |+> Instance [
            Constructor !| Node

            "items" =? !| Node
        ]
        |> ignore

    AssignmentNode
        |=> Inherits Node
        |+> Instance [
            Constructor ((SymbolNode + AccessorNode) * IndexNode * Node)
            Constructor (SymbolNode * Node)

            "object" =? (SymbolNode + AccessorNode)

            "value" =? Node

            "index" =? IndexNode + NullValue

            "name" =? T<string>
        ]
        |> ignore

    BlockNode
        |=> Inherits Node
        |+> Instance [
            Constructor (!| (Node + (Node * T<bool>)))

            "blocks" =? !| (Node * T<bool>)
        ]
        |> ignore

    ConditionalNode
        |=> Inherits Node
        |+> Instance [
            Constructor (Node * Node * Node)

            "condition" =? Node

            "trueExpr" =? Node

            "falseExpr" =? Node
        ]
        |> ignore

    ConstantNode
        |=> Inherits Node
        |+> Instance [
            Constructor T<obj>

            "value" =? T<obj>
        ]
        |> ignore

    FunctionAssignmentNode
        |=> Inherits Node
        |+> Instance [
            Constructor (T<string> * !| T<string> * Node)

            "name" =? T<string>
            "params" =? !| T<string>
            "expr" =? Node
        ]
        |> ignore

    FunctionNode
        |=> Inherits Node
        |+> Instance [
            Constructor ((Node + T<string>) * !| Node)

            "fn" =? Node + T<string>
            "args" =? !| Node
        ]
        |> ignore

    IndexNode
        |=> Inherits Node
        |+> Instance [
            Constructor (!| Node * !? T<bool>)

            "dimension" =? !| Node
            "dotNotation" =? T<bool>
        ]
        |> ignore

    ObjectNode
        |=> Inherits Node
        |+> Instance [
            Constructor (T<string> * Node)

            "properties" =? T<string> * Node
        ]
        |> ignore

    OperatorNode
        |=> Inherits Node
        |+> Instance [
            Constructor (T<string> * T<string> * !| Node)

            "isUnary" => T<unit> ^-> T<bool>
            "isBinary" => T<unit> ^-> T<bool>

            "op" =? T<string>
            "fn" =? T<string>
            "args" =? !| Node
            "implicit" =? T<bool>
        ]
        |> ignore

    ParenthesisNode
        |=> Inherits Node
        |+> Instance [
            Constructor Node

            "content" =? Node
        ]
        |> ignore

    RangeNode
        |=> Inherits Node
        |+> Instance [
            Constructor (Node * Node * !? Node)

            "start" =? Node
            "end" =? Node
            "step" =? Node
        ]
        |> ignore

    RelationalNode
        |=> Inherits Node
        |+> Instance [
            Constructor ((!| T<string>) * (!| Node))

            "conditionals" =? !| T<string>
            "params" =? !| Node
        ]
        |> ignore

    SymbolNode
        |=> Inherits Node
        |+> Instance [
            Constructor T<string>

            "name" =? T<string>
        ]
        |> ignore

    let Index =
        Class "Index"
        |> importFromMathJS "Index"
        |+> Instance [
            Constructor (T<string> + T<int> + BaseNumber)

            "dimension" => T<int> ^-> T<obj>
            "isScalar" => T<unit> ^-> T<bool>
            "min" => T<unit> ^-> !| T<float>
            "max" => T<unit> ^-> !| T<float>
            "forEach" => T<JavaScript.Function> ^-> T<unit>
            "map" => T<JavaScript.Function> ^-> TSelf
            "clone" => T<unit> ^-> TSelf
            "size" => T<unit> ^-> !| T<int>
            "toArray" => T<unit> ^-> !| T<obj>
            "toJSON" => T<unit> ^-> T<obj>
            "toString" => T<unit> ^-> T<string>
            "valueOf" => T<unit> ^-> T<string>
            "isIndex" =? T<bool>
        ]

    let Schur =
        Pattern.Config "Schur" {
            Required = [
                "U", Vector + Matrix
                "T", Vector + Matrix
            ]
            Optional = []
        }

    let QR =
        Pattern.Config "QR" {
            Required = [
                "Q", Vector + Matrix
                "R", Vector + Matrix
            ]
            Optional = []
        }

    let LU =
        Pattern.Config "LU" {
            Required = [
                "L", Vector + Matrix
                "U", Vector + Matrix
                "p", !| T<int>
            ]
            Optional = []
        }

    /// The abstract math.js `Matrix` type; `DenseMatrix` and `SparseMatrix`
    /// are its concrete implementations (see `Math.Matrix` / `Math.Sparse`).
    let MatrixClass =
        Class "Matrix"
        |> importFromMathJS "Matrix"
        |+> Instance [
            "type" =? T<string>

            "storage" => T<unit> ^-> T<string>
            "datatype" => T<unit> ^-> T<string>
            "create" => Vector * !? T<string> ^-> T<unit>
            "subset" => Index * !? T<obj> * !? T<obj> ^-> TSelf
            "get" => !| T<int> ^-> T<obj>
            "set" => !| T<int> * T<obj> * !? (T<int> + T<string>) ^-> TSelf
            "resize" => (T<int> + !| T<int>) * !? (T<int> + T<string>) ^-> TSelf
            "reshape" => !| T<int> ^-> TSelf
            "clone" => T<unit> ^-> TSelf
            "size" => T<unit> ^-> !| T<int>
            "map" => T<JavaScript.Function> * !? T<bool> ^-> TSelf
            "forEach" => T<JavaScript.Function> * !? T<bool> ^-> T<unit>
            "toArray" => T<unit> ^-> T<obj>
            "valueOf" => T<unit> ^-> T<obj>
            "format" => !? T<obj> ^-> T<string>
            "toString" => T<unit> ^-> T<string>
            "toJSON" => T<unit> ^-> T<obj>
            "diagonal" => !? (T<int> + BaseNumber.Type) ^-> TSelf
            "swapRows" => T<int> * T<int> ^-> TSelf
            "isMatrix" =? T<bool>
        ]

    let DenseMatrix =
        Class "DenseMatrix"
        |> importFromMathJS "DenseMatrix"
        |> WithTSType "any" // not in the typings of mathjs
        |=> Inherits MatrixClass
        |+> Instance [
            Constructor ((Matrix + Vector + T<obj>)?data)
            |> viaModule "DenseMatrix" "$data"
            Constructor ((Matrix + Vector + T<obj>)?data * T<string>?datatype)
            |> viaModule "DenseMatrix" "$data, $datatype"

            "rows" =? T<int>
            "columns" =? T<int>
            "isDenseMatrix" =? T<bool>
        ]

    let SparseMatrix =
        Class "SparseMatrix"
        |> importFromMathJS "SparseMatrix"
        |> WithTSType "any" // not in the typings of mathjs
        |=> Inherits MatrixClass
        |+> Instance [
            Constructor ((Matrix + Vector + T<obj>)?data)
            |> viaModule "SparseMatrix" "$data"
            Constructor ((Matrix + Vector + T<obj>)?data * T<string>?datatype)
            |> viaModule "SparseMatrix" "$data, $datatype"

            "density" => T<unit> ^-> T<float>
            "isSparseMatrix" =? T<bool>
        ]

    let ImmutableDenseMatrix =
        Class "ImmutableDenseMatrix"
        |> importFromMathJS "ImmutableDenseMatrix"
        |> WithTSType "any" // not in the typings of mathjs
        |=> Inherits MatrixClass
        |+> Instance [
            Constructor ((Matrix + Vector + T<obj>)?data)
            |> viaModule "ImmutableDenseMatrix" "$data"
            Constructor ((Matrix + Vector + T<obj>)?data * T<string>?datatype)
            |> viaModule "ImmutableDenseMatrix" "$data, $datatype"

            "isImmutableDenseMatrix" =? T<bool>
        ]

    let RangeClass =
        Class "Range"
        |> importFromMathJS "Range"
        |> WithTSType "any" // not in the typings of mathjs
        |+> Instance [
            Constructor ((BaseNumber.Type + T<float> + T<bigint> + Fraction.Type)?start * (BaseNumber.Type + T<float> + T<bigint> + Fraction.Type)?``end``)
            |> viaModule "Range" "$start, $end"
            Constructor ((BaseNumber.Type + T<float> + T<bigint> + Fraction.Type)?start * (BaseNumber.Type + T<float> + T<bigint> + Fraction.Type)?``end`` * (BaseNumber.Type + T<float> + T<bigint> + Fraction.Type)?step)
            |> viaModule "Range" "$start, $end, $step"
            Constructor ((BaseNumber.Type + T<float> + T<bigint> + Fraction.Type)?start * (BaseNumber.Type + T<float> + T<bigint> + Fraction.Type)?``end`` * (BaseNumber.Type + T<float> + T<bigint> + Fraction.Type)?step * T<bool>?includeEnd)
            |> viaModule "Range" "$start, $end, $step, $includeEnd"

            "start" =? T<obj>
            "end" =? T<obj>
            "step" =? T<obj>
            "includeEnd" =? T<bool>

            "clone" => T<unit> ^-> TSelf
            "size" => T<unit> ^-> !| T<int>
            "min" => T<unit> ^-> (BaseNumber.Type + T<float> + T<bigint> + Fraction.Type)
            "max" => T<unit> ^-> (BaseNumber.Type + T<float> + T<bigint> + Fraction.Type)
            "forEach" => T<JavaScript.Function> ^-> T<unit>
            "map" => T<JavaScript.Function> ^-> TSelf
            "toArray" => T<unit> ^-> !| T<obj>
            "valueOf" => T<unit> ^-> !| T<obj>
            "format" => !? T<obj> ^-> T<string>
            "toString" => T<unit> ^-> T<string>
            "toJSON" => T<unit> ^-> T<obj>
            "isRange" =? T<bool>
        ]

    let ResultSet =
        Class "ResultSet"
        |> importFromMathJS "ResultSet"
        |+> Instance [
            "type" =? T<string>
            "entries" =? !| T<obj>
            "valueOf" => T<unit> ^-> !| T<obj>
            "toString" => T<unit> ^-> T<string>
            "toJSON" => T<unit> ^-> T<obj>
            "isResultSet" =? T<bool>
        ]

    let Help =
        Class "Help"
        |> importFromMathJS "Help"
        |+> Instance [
            Constructor T<obj>

            "type" =? T<string>
            "doc" =? T<obj>
            "valueOf" => T<unit> ^-> T<string>
            "toString" => T<unit> ^-> T<string>
            "toJSON" => T<unit> ^-> T<string>
            "isHelp" =? T<bool>
        ]

    let ArgumentsError =
        Class "ArgumentsError"
        |> importFromMathJS "ArgumentsError"
        |> WithTSType "any" // not in the typings of mathjs
        |+> Instance [
            Constructor (T<string>?fn * T<float>?count * T<float>?min)
            |> viaModule "ArgumentsError" "$fn, $count, $min"
            "name" =? T<string>
            "isArgumentsError" =? T<bool>
        ]

    let DimensionError =
        Class "DimensionError"
        |> importFromMathJS "DimensionError"
        |> WithTSType "any" // not in the typings of mathjs
        |+> Instance [
            Constructor (T<obj>?actual * T<obj>?expected)
            |> viaModule "DimensionError" "$actual, $expected"
            Constructor (T<obj>?actual * T<obj>?expected * T<string>?relation)
            |> viaModule "DimensionError" "$actual, $expected, $relation"
            "name" =? T<string>
            "isDimensionError" =? T<bool>
        ]

    let IndexError =
        Class "IndexError"
        |> importFromMathJS "IndexError"
        |> WithTSType "any" // not in the typings of mathjs
        |+> Instance [
            Constructor (T<obj>?index)
            |> viaModule "IndexError" "$index"
            Constructor (T<obj>?index * T<obj>?min)
            |> viaModule "IndexError" "$index, $min"
            Constructor (T<obj>?index * T<obj>?min * T<string>?max)
            |> viaModule "IndexError" "$index, $min, $max"
            "name" =? T<string>
            "isIndexError" =? T<bool>
        ]

    let mathOps isInst : CodeModel.IClassMember list =
        let (=!>) n f =
            if isInst then
                n => f
            else
                n =!> f
        [
            //expression
            "compile" =!> (T<string> + !| T<string>) ^-> T<obj>

            "evaluate" =!> WithTypes AllValues (fun t -> (T<string> ^-> t) + (T<string> * Scope ^-> t) + (!| T<string> ^-> t) + (!| T<string> * Scope ^-> t))

            // the typings of mathjs only allow a function
            "help" => (T<JavaScript.Function> + T<string> + T<obj>)?search ^-> T<obj>
            |> Import "help" "mathjs"
            |> WithInline "$import($search as any)"

            "parser" =!> T<unit> ^-> Parser



            "config" =!> Config.Type ^-> T<unit>
            |> WithComment "Configure the math engine."

            "chain" =!> WithTypes AllValues (fun t -> !? t ^-> Chain.Type)
            |> WithComment "Chain functions."

            "import" =!> (!| T<string * JavaScript.Function> + !| T<JavaScript.Function>) * !? Options.Type
            |> WithComment "Import custom function and values."

            "typed" =!> !? T<string> * T<obj> ^-> T<JavaScript.Function>
            |> WithComment "Creates a typed function."

            "factory" =!> T<string> * !| T<string> * T<JavaScript.Function> * !? T<obj> ^-> T<JavaScript.Function>
            |> WithComment "Creates a factory function"

            //construction
            "bignumber" =!> WithTypes AllValues (fun t -> (t ^-> BaseNumber) + (T<string> ^-> BaseNumber))

            "bigint" =!> WithTypes AllValues (fun t -> (t ^-> BaseNumber) + (T<string> ^-> BaseNumber))

            "boolean" =!> WithTypes AllValues (fun t -> (t ^-> T<bool>) + T<string> ^-> T<bool>)

            "complex" =!> (T<unit> + T<float> + T<Complex> + T<string> + Vector ^-> T<Complex>) + (T<float> * T<float> ^-> T<Complex>)
            // the typings of mathjs only allow two numbers
            "complex" => T<float>?re * T<string>?im ^-> T<Complex>
            |> Import "complex" "mathjs"
            |> WithInline "$import($re, $im as any)"

            "createUnit" =!> T<string> * (T<string> * Unit.Type) * T<obj> ^-> Unit.Type

            "fraction" =!> (T<float> * T<float> ^-> Fraction.Type) + (T<string> ^-> Fraction.Type)

            "fraction" =!> WithTypes AllValues (fun t -> t ^-> Fraction.Type)

            "index" =!> Vector ^-> Index

            "reviver" =!> T<unit> ^-> T<JavaScript.Function>

            "replacer" =!> T<unit> ^-> T<JavaScript.Function>

            "matrix" =!> !? Matrix * !? T<string> * !? T<string> ^-> Matrix

            "number" =!> WithTypes AllValues (fun t -> t * !? T<string> ^-> t)
        
            "sparse" =!> WithTypes AllValues (fun t -> !? t * !? T<string> ^-> Matrix)

            "splitUnit" =!> Unit * !| T<string> ^-> Vector

            "string" =!> WithTypes AllValues (fun t -> t ^-> T<string>)

            "unit" =!> WithTypes AllValues (fun t -> t * T<string> ^-> Unit.Type) + (T<string> ^-> Unit.Type)

            "parse" =!> (!| T<string>) ^-> !| Node

            "parse" =!> (T<string>) ^-> Node

            // parser customization

            "parse.isAlpha" =!> T<string> * T<string> * T<string> ^-> T<bool>

            "parse.isValidLatinOrGreek" =!> T<string> ^-> T<bool>

            "parse.isValidMathSymbol" =!> T<string> * T<string> ^-> T<bool>

            "parse.isWhitespace" =!> T<string> * T<int> ^-> T<bool>

            "parse.isDecimalMark" =!> T<string> * T<string> ^-> T<bool>

            "parse.isDigitDot" =!> T<string> ^-> T<bool>

            "parse.isDigit" =!> T<string> ^-> T<bool>

            "parse.isHexDigit" =!> T<string> ^-> T<bool>

            //algebra
            "derivative" =!> (Node + T<string>) * (SymbolNode + T<string>) * !? DerivativeOption ^-> Node

            "leafCount" =!> (Node + T<string>) ^-> T<int>

            "lsolve" =!> BaseNumber * BaseNumber ^-> BaseNumber

            "lsolveAll" =!> BaseNumber * BaseNumber ^-> BaseNumber

            "lup" =!> (Vector + Matrix) ^-> LU

            "lusolve" =!> (Matrix + Vector + T<obj>) * BaseNumber ^-> BaseNumber

            "lyap" =!> (Matrix + Vector) * (Matrix + Vector) ^-> (Matrix + Vector)

            "polynomialRoot" =!> BaseNumber * BaseNumber * BaseNumber * BaseNumber ^-> Vector

            "qr" =!> (Vector + Matrix) ^-> QR

            "rationalize" =!> (Node + T<string>) * !? (T<bool> + T<obj>) * !? T<bool> ^-> Node + T<obj>

            "resolve" =!> (Node + T<string>) * T<obj> ^-> Node + !| Node

            "schur" =!> (Vector + Matrix) ^-> Schur

            "simplify" =!> (Node + T<string>) * !? (T<string * string> + T<string> + T<JavaScript.Function>) ^-> Node

            "simplifyConstant" =!> (Node + T<string>) * !? T<obj> ^-> Node

            "simplifyCore" =!> (Node + T<string>) * !? T<obj> ^-> Node

            "slu" =!> Matrix * T<float> * T<float> ^-> T<obj>

            "sylvester" =!> (Vector + Matrix) * (Vector + Matrix) * (Vector + Matrix) ^-> (Vector + Matrix)

            "symbolicEqual" =!> (Node + T<string>) * (Node + T<string>) * !? T<obj> ^-> T<bool>

            "usolve" =!> BaseNumber * BaseNumber ^-> BaseNumber

            "usolveAll" =!> BaseNumber * BaseNumber ^-> BaseNumber

            //arithmetic
            "abs" =!> WithTypes AllValues (fun t -> t ^-> t)

            "add" =!> WithTypes AllValues (fun t -> (t * t *+ t) ^-> t)

            "cbrt" =!> WithTypes AllValues (fun t -> t * !? T<bool> ^-> t)

            "ceil" =!> WithTypes AllValues (fun t -> t ^-> t)

            "cube" =!> WithTypes AllValues (fun t -> t ^-> t)

            "divide" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "dotDivide" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "dotMultiply" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "dotPow" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "exp" =!> WithTypes AllValues (fun t -> t ^-> t)

            "expm1" =!> WithTypes AllValues (fun t -> t ^-> t)

            "fix" =!> WithTypes AllValues (fun t -> t ^-> t)

            "floor" =!> WithTypes AllValues (fun t -> t ^-> t)

            "gcd" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "hypot" =!> WithTypes AllValues (fun t -> t *+ t ^-> t)

            "invmod" =!> WithTypes AllValues (fun t -> t *+ t ^-> t)

            "lcm" =!> WithTypes AllValues (fun t -> t *+ t ^-> t)

            "log" =!> WithTypes AllValues (fun t -> t * !? t ^-> t)

            "log10" =!> WithTypes AllValues (fun t -> t ^-> t)

            "log1p" =!> WithTypes AllValues (fun t -> t ^-> t)

            "log2" =!> WithTypes AllValues (fun t -> t ^-> t)

            "mod" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "multiply" =!> (WithTypes Numbers (fun t -> (t * t *+ t) ^-> t)) + (Vector * Vector *+ Vector ^-> Vector) + (Matrix * Vector *+ Vector ^-> Vector) + (Matrix * Matrix *+ Matrix ^-> Matrix)

            "norm" =!>  WithTypes AllValues (fun t -> t * !? t ^-> t)

            "nthRoot" =!>  WithTypes AllValues (fun t -> t * !? t ^-> t)

            "nthRoots" =!> WithTypes AllValues (fun t -> t * !? t ^-> !| t)

            "pow" =!>  WithTypes AllValues (fun t -> t * t ^-> t)

            "round" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "sign" =!> WithTypes AllValues (fun t -> t ^-> t)

            "sqrt" =!> WithTypes AllValues (fun t -> t ^-> t)

            "square" =!> WithTypes AllValues (fun t -> t ^-> t)

            "subtract" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "unaryMinus" =!> WithTypes AllValues (fun t -> t ^-> t)

            "unaryPlus" =!> WithTypes AllValues (fun t -> t ^-> t)

            "xgcd" =!> WithTypes AllValues (fun t -> t * t ^-> !| t)

            //bitwise
            "bitAnd" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "bitNot" =!> WithTypes AllValues (fun t -> t ^-> t)

            "bitOr" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "bitXor" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "leftShift" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "rightArithShift" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "rightLogShift" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            //combinatorics
            "bellNumbers" =!> WithTypes AllValues (fun t -> t ^-> t)

            "catalan" =!> WithTypes AllValues (fun t -> t ^-> t)

            "composition" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "stirlingS2" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            //complex
            "arg" =!> WithTypes AllValues (fun t -> t ^-> t)

            "conj" =!> WithTypes AllValues (fun t -> t ^-> t)

            "im" =!> WithTypes AllValues (fun t -> t ^-> t)

            "re" =!> WithTypes AllValues (fun t -> t ^-> t)

            //geometry
            "distance" =!> WithTypes Matrices (fun t -> t * t ^-> T<bigint>)

            "intersect" =!> WithTypes Matrices (fun t -> t * t * t * t ^-> Vector)

            //logic
            "and" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "not" =!> WithTypes AllValues (fun t -> t ^-> t)

            "or" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "xor" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            //matrix
            "apply" =!> (BaseNumber) * T<int> * T<JavaScript.Function> ^-> BaseNumber
            |> ObsoleteWithMessage "Deprecated in math.js 14.2; use MapSlices instead."

            "mapSlices" =!> (BaseNumber) * T<int> * T<JavaScript.Function> ^-> BaseNumber

            "column" =!> (BaseNumber) * T<int> ^-> (BaseNumber)

            "count" =!> (BaseNumber + T<string>) ^-> T<int>

            "concat" =!> WithTypes Matrices (fun t -> !| t ^-> t)

            "cross" =!> WithTypes Matrices (fun t -> t * t ^-> t)

            "ctranspose" =!> (BaseNumber) ^-> (BaseNumber)

            "det" =!> WithTypes Matrices (fun t -> t ^-> T<float>)

            "diag" =!> WithTypes Matrices (fun t -> t * !?  (WithTypes Numbers (fun f -> f)) * !? T<string> ^-> t)

            "diff" =!> (BaseNumber) * !? T<int> ^-> (BaseNumber)

            "dot" =!> WithTypes Matrices (fun t -> t * t ^-> T<float>)            

            "eigs" =!> (BaseNumber) * BaseNumber ^-> T<obj>

            "expm" =!> Matrix ^-> Matrix

            "filter" =!> WithTypes Matrices (fun t -> t * (T<JavaScript.Function> + T<string>) ^-> t)

            "fft" =!> (Matrix + Vector) ^-> (Matrix + Vector)

            "flatten" =!> WithTypes Matrices (fun t -> t ^-> t)

            "forEach" =!> WithTypes Matrices (fun t -> t * T<JavaScript.Function> ^-> T<unit>)

            "getMatrixDataType" =!> (!| Matrix + Vector) ^-> T<string>

            "identity" =!> WithTypes Matrices (fun t -> T<int> * T<int> ^-> (t + T<int>))

            "ifft" =!> (Matrix + Vector) ^-> (Matrix + Vector)

            "inv" =!> WithTypes AllValues (fun t -> t)

            "kron" =!> WithTypes Matrices (fun t -> t * t ^-> t)

            "map" =!> WithTypes Matrices (fun t -> t * T<JavaScript.Function> ^-> t)

            "matrixFromColumns" =!> !+ BaseNumber ^-> BaseNumber

            "matrixFromFunction" =!> (BaseNumber) * ((T<JavaScript.Function> * !? T<string> * !? T<string>) + (T<string> * !? T<string> * T<JavaScript.Function>)) ^-> (BaseNumber)            

            "matrixFromRows" =!> !+ BaseNumber ^-> BaseNumber

            "ones" =!> WithTypes Matrices (fun t -> !+ T<int> ^-> t + T<int>)

            "partitionSelect" =!> WithTypes Matrices (fun t -> t * T<int> * (T<string> + T<JavaScript.Function>) ^-> T<float>)

            "range" =!> WithTypes Matrices (fun t -> T<string> * !? (T<int> + T<bigint>) * !? (T<int> + T<bigint>) * !? (T<int> + T<bigint>) * !? T<bool> ^-> t)

            "reshape" =!> WithTypes Matrices (fun t -> t * !| T<int> ^-> t)

            "resize" =!> WithTypes Matrices (fun t -> t * t * !? (T<int> + T<string>) ^-> t)

            "rotate" =!> (BaseNumber) * BaseNumber * !? (BaseNumber) ^-> (BaseNumber)

            "rotationMatrix" =!> BaseNumber * !? (BaseNumber) * !? T<string> ^-> (BaseNumber)

            "row" =!> (BaseNumber) * T<int> ^-> (BaseNumber)

            "size" =!> WithTypes Matrices (fun t -> WithTypes AllValues (fun f -> f) ^-> t)

            "sort" =!> WithTypes Matrices (fun t -> t * (T<string> + T<JavaScript.Function>) ^-> t)

            "sqrtm" =!> (BaseNumber) ^-> (BaseNumber)

            "squeeze" =!> WithTypes Matrices (fun t -> t ^-> Matrix)

            "subset" =!> WithTypes Matrices (fun t -> (t + T<string>) * T<int> * !? (t + T<int>) * !? Index ^-> (t + T<string>))

            "trace" =!> WithTypes Matrices (fun t -> t ^-> T<float>)

            "transpose" =!> WithTypes Matrices (fun t -> t ^-> t)

            "zeros" =!> WithTypes Matrices (fun t -> !+ T<int> ^-> t)

            // numeric

            "solveODE" =!> ((Vector + Matrix) * (BaseNumber + Vector + Matrix + Unit) ^-> (BaseNumber + Vector + Matrix + Unit)) * (Vector + Matrix) * (BaseNumber + Vector + Matrix + Unit) * !? T<obj> ^-> T<obj>

            //probability
            "combinations" =!> (T<int> + T<bigint>) * (T<int> + T<bigint>) ^-> (T<int> + T<bigint>)

            "combinationsWithRep" =!> (T<int> + T<bigint>) * (T<int> + T<bigint>) ^-> (T<int> + T<bigint>)

            "factorial" =!> WithTypes Numbers (fun t -> t ^-> t)

            "gamma" =!> WithTypes Matrices (fun t -> (t + T<int>) ^-> (t + T<int>))

            "kldivergence" =!> WithTypes Matrices (fun t -> t * t ^-> T<int>)

            "lgamma" =!> WithTypes ComplexAndNumber (fun t -> t ^-> t)

            "multinomial" =!> !+ (T<int> + T<bigint>) ^-> (T<int> + T<bigint>)

            "permutations" =!> (T<int> + T<bigint>) * !? (T<int> + T<bigint>) ^-> (T<int> + T<bigint>)

            "pickRandom" =!> Vector * !? T<int> * !? Vector ^-> Vector

            "random" =!> WithTypes Matrices (fun t -> !? t * !? T<int> * !? T<int> ^-> (T<int> + t))

            "randomInt" =!> WithTypes Matrices (fun t -> T<int> * !? T<int> ^-> (T<int> + t))

            "randomInt" =!> WithTypes Matrices (fun t -> t * !? T<int> * !? T<int> ^-> (T<int> + t))

            //relational
            "compare" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "compareNatural" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "compareText" =!> (T<string> + BaseNumber) ^-> T<int> + BaseNumber

            "deepEqual" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "equal" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "equalText" =!> (T<string> + BaseNumber) ^-> T<int> + BaseNumber

            "larger" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "largerEq" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "smaller" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "smallerEq" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            "unequal" =!> WithTypes AllValues (fun t -> t * t ^-> t)

            //set functions
            "setCartesian" =!> (BaseNumber) * (BaseNumber) ^-> (BaseNumber)

            "setDifference" =!> (BaseNumber) * (BaseNumber) ^-> (BaseNumber)

            "setDistinct" =!> (BaseNumber) ^-> (BaseNumber)

            "setIntersect" =!> (BaseNumber) * (BaseNumber) ^-> (BaseNumber)

            "setIsSubset" =!> (BaseNumber) * (BaseNumber) ^-> T<bool>

            "setMultiplicity" =!> BaseNumber * (BaseNumber) ^-> T<int>

            "setPowerset" =!> (BaseNumber) ^-> !| (BaseNumber)

            "setSize" =!> (BaseNumber) ^-> T<int>

            "setSymDifference" =!> (BaseNumber) * (BaseNumber) ^-> (BaseNumber)

            "setUnion" =!> (BaseNumber) * (BaseNumber) ^-> (BaseNumber)

            //signal

            "freqz" =!> !| BaseNumber * !| BaseNumber * !? (!| BaseNumber) ^-> T<obj>

            "zpk2tf" =!> !| BaseNumber * !| BaseNumber * !? T<int> ^-> !|(!| BaseNumber)

            //special
            "erf" =!> WithTypes Matrices (fun t -> (T<int> + t) ^-> (T<int> + t))

            "zeta" =!> WithTypes ComplexAndNumber (fun t -> t ^-> t)
            
            //statistics
            "corr" =!> (Vector + Matrix) * (Vector + Matrix) ^-> T<float>

            "cumsum" =!> BaseNumber *+ BaseNumber ^-> BaseNumber
            
            "mad" =!> WithTypes Matrices (fun t -> t ^-> T<float>)

            "max" =!> WithTypes Matrices (fun t -> t ^-> T<float>)
            
            "mean" =!> WithTypes Matrices (fun t -> t ^-> T<float>)

            "median" =!> WithTypes Matrices (fun t -> t ^-> T<float>)

            "min" =!> WithTypes Matrices (fun t -> t ^-> T<float>)

            "mode" =!> WithTypes Matrices (fun t -> t ^-> T<float>)

            "prod" =!> WithTypes Matrices (fun t -> t ^-> T<float>)

            "quantileSeq" =!> WithTypes Matrices (fun t -> t *+ !? (T<int> + T<bigint> + Vector) * !? T<bool> ^-> T<float>)

            "std" =!> WithTypes Matrices (fun t -> t * !? T<string> ^-> T<float>)
            
            "sum" =!> WithTypes Matrices (fun t -> t ^-> T<float>)

            "variance" =!> WithTypes Matrices (fun t -> t ^-> T<float>) 

            //string
            "bin" =!> T<string> * !? T<int> ^-> T<string>

            "format" =!> WithTypes AllValues (fun t -> t * !? T<int> * !? T<JavaScript.Function> ^-> T<string>)

            "hex" =!> T<string> * !? T<int> ^-> T<string>

            "oct" =!> T<string> * !? T<int> ^-> T<string>

            "print" =!>  WithTypes AllValues (fun t -> T<string> * !| t * !? T<int> ^-> T<string>)

            //trigonometry
            "acos" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "acosh" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "acot" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "acoth" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "acsc" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "acsch" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "asec" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "asech" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "asin" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "asinh" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "atan" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "atan2" =!> WithTypes AllValues (fun t -> t * t ^-> t)
            
            "atanh" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "cos" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "cosh" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "cot" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "coth" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "csc" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "csch" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "sec" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "sech" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "sin" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "sinh" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "tan" =!> WithTypes AllValues (fun t -> t ^-> t)
            
            "tanh" =!> WithTypes AllValues (fun t -> t ^-> t)

            //unit
            "to" =!> (Unit.Type + BaseNumber) * (Unit.Type + BaseNumber) ^-> (Unit.Type + BaseNumber)

            "toBest" =!> Unit.Type * !? (T<string> + !| (T<string> + Unit.Type)) * !? T<obj> ^-> Unit.Type

            //fractions
            "num" =!> WithTypes FractionValues (fun t -> t ^-> T<bigint>)

            "den" =!> WithTypes FractionValues (fun t -> t ^-> T<bigint>)

            "bernoulli" =!> (T<float> + T<bigint> + BaseNumber.Type + Fraction.Type) ^-> (T<float> + Fraction.Type + BaseNumber.Type)

            //low-level scalar helpers
            "addScalar" =!> WithTypes ScalarValues (fun t -> t * t ^-> t)

            "subtractScalar" =!> WithTypes ScalarValues (fun t -> t * t ^-> t)

            "multiplyScalar" =!> WithTypes ScalarValues (fun t -> t * t ^-> t)

            "divideScalar" =!> WithTypes ScalarValues (fun t -> t * t ^-> t)

            "equalScalar" =!> WithTypes ScalarValues (fun t -> t * t ^-> T<bool>)

            //utils
            "clone" =!> WithTypes AllValues (fun t -> t ^-> t)

            "hasNumericValue" =!> T<obj> ^-> T<bool>

            "isInteger" =!> WithTypes AllValues (fun t -> t ^-> T<bool>)
            
            "isNaN" =!> WithTypes AllValues (fun t -> t ^-> T<bool>)
            
            "isNegative" =!> WithTypes AllValues (fun t -> t ^-> T<bool>)
            
            "isNumeric" =!> WithTypes AllValues (fun t -> t ^-> T<bool>)
            
            "isPositive" =!> WithTypes AllValues (fun t -> t ^-> T<bool>)
            
            "isPrime" =!> WithTypes AllValues (fun t -> t ^-> T<bool>)
            
            "isZero" =!> WithTypes AllValues (fun t -> t ^-> T<bool>)

            "numeric" =!> T<string> + BaseNumber * !? T<string> ^-> BaseNumber
            
            "typeOf" =!> T<obj> ^-> T<string>

            "nullish" =!> T<obj> * T<obj> ^-> T<obj>

            "pinv" =!> (Vector + Matrix) ^-> (Vector + Matrix)

            "isBounded" =!> T<obj> ^-> T<bool>

            "isFinite" =!> T<obj> ^-> T<bool>

            //type checks
            "isAccessorNode" =!> T<obj> ^-> T<bool>

            "isArray" =!> T<obj> ^-> T<bool>

            "isArrayNode" =!> T<obj> ^-> T<bool>

            "isAssignmentNode" =!> T<obj> ^-> T<bool>

            "isBigInt" =!> T<obj> ^-> T<bool>

            "isBigNumber" =!> T<obj> ^-> T<bool>

            "isBlockNode" =!> T<obj> ^-> T<bool>

            "isBoolean" =!> T<obj> ^-> T<bool>

            "isChain" =!> T<obj> ^-> T<bool>

            "isCollection" =!> T<obj> ^-> T<bool>

            "isComplex" =!> T<obj> ^-> T<bool>

            "isConditionalNode" =!> T<obj> ^-> T<bool>

            "isConstantNode" =!> T<obj> ^-> T<bool>

            "isDate" =!> T<obj> ^-> T<bool>

            "isDenseMatrix" =!> T<obj> ^-> T<bool>

            "isFraction" =!> T<obj> ^-> T<bool>

            "isFunction" =!> T<obj> ^-> T<bool>

            "isFunctionAssignmentNode" =!> T<obj> ^-> T<bool>

            "isFunctionNode" =!> T<obj> ^-> T<bool>

            "isHelp" =!> T<obj> ^-> T<bool>

            "isIndex" =!> T<obj> ^-> T<bool>

            "isIndexNode" =!> T<obj> ^-> T<bool>

            "isMap" =!> T<obj> ^-> T<bool>

            "isMatrix" =!> T<obj> ^-> T<bool>

            "isNode" =!> T<obj> ^-> T<bool>

            "isNull" =!> T<obj> ^-> T<bool>

            "isNumber" =!> T<obj> ^-> T<bool>

            "isObject" =!> T<obj> ^-> T<bool>

            "isObjectNode" =!> T<obj> ^-> T<bool>

            "isObjectWrappingMap" =!> T<obj> ^-> T<bool>

            "isOperatorNode" =!> T<obj> ^-> T<bool>

            "isParenthesisNode" =!> T<obj> ^-> T<bool>

            "isPartitionedMap" =!> T<obj> ^-> T<bool>

            "isRange" =!> T<obj> ^-> T<bool>

            "isRangeNode" =!> T<obj> ^-> T<bool>

            "isRegExp" =!> T<obj> ^-> T<bool>

            "isRelationalNode" =!> T<obj> ^-> T<bool>

            "isResultSet" =!> T<obj> ^-> T<bool>

            "isSparseMatrix" =!> T<obj> ^-> T<bool>

            "isString" =!> T<obj> ^-> T<bool>

            "isSymbolNode" =!> T<obj> ^-> T<bool>

            "isUndefined" =!> T<obj> ^-> T<bool>

            "isUnit" =!> T<obj> ^-> T<bool>
        ]

    let mathProps isInst: CodeModel.IClassMember list =
        let (=?!) n f =
            if isInst then
                n =? f
            else
                n =?! f
        [
            "E" =?! T<float>

            "i" =?! T<Complex>

            "Infinity" =?! T<float>
            
            "LN2" =?! T<float>
            
            "LN10" =?! T<float>
            
            "LOG2E" =?! T<float>
            
            "LOG10E" =?! T<float>

            "NaN" =?! NaNValue

            "null" =?! NullValue
            
            "phi" =?! T<float>
            
            "pi" =?! T<float>

            "PI" =?! T<float>
            
            "SQRT1_2" =?! T<float>

            "SQRT2" =?! T<float>

            "tau" =?! T<float>

            //physical constants
            "atomicMass" =?! Unit.Type

            "avogadro" =?! Unit.Type

            "bohrMagneton" =?! Unit.Type

            "bohrRadius" =?! Unit.Type

            "boltzmann" =?! Unit.Type

            "classicalElectronRadius" =?! Unit.Type

            "conductanceQuantum" =?! Unit.Type

            "coulomb" =?! Unit.Type

            "coulombConstant" =?! Unit.Type

            "deuteronMass" =?! Unit.Type

            "efimovFactor" =?! Unit.Type

            "electricConstant" =?! Unit.Type

            "electronMass" =?! Unit.Type

            "elementaryCharge" =?! Unit.Type

            "faraday" =?! Unit.Type

            "fermiCoupling" =?! Unit.Type

            "fineStructure" =?! Unit.Type

            "firstRadiation" =?! Unit.Type

            "gasConstant" =?! Unit.Type

            "gravitationConstant" =?! Unit.Type

            "gravity" =?! Unit.Type

            "hartreeEnergy" =?! Unit.Type

            "inverseConductanceQuantum" =?! Unit.Type

            "klitzing" =?! Unit.Type

            "loschmidt" =?! Unit.Type

            "magneticConstant" =?! Unit.Type

            "magneticFluxQuantum" =?! Unit.Type

            "molarMass" =?! Unit.Type

            "molarMassC12" =?! Unit.Type

            "molarPlanckConstant" =?! Unit.Type

            "molarVolume" =?! Unit.Type

            "neutronMass" =?! Unit.Type

            "nuclearMagneton" =?! Unit.Type

            "planckCharge" =?! Unit.Type

            "planckConstant" =?! Unit.Type

            "planckLength" =?! Unit.Type

            "planckMass" =?! Unit.Type

            "planckTemperature" =?! Unit.Type

            "planckTime" =?! Unit.Type

            "protonMass" =?! Unit.Type

            "quantumOfCirculation" =?! Unit.Type

            "reducedPlanckConstant" =?! Unit.Type

            "rydberg" =?! Unit.Type

            "sackurTetrode" =?! Unit.Type

            "secondRadiation" =?! Unit.Type

            "speedOfLight" =?! Unit.Type

            "stefanBoltzmann" =?! Unit.Type

            "thomsonCrossSection" =?! Unit.Type

            "vacuumImpedance" =?! Unit.Type

            "weakMixingAngle" =?! Unit.Type

            "wienDisplacement" =?! Unit.Type

            //legacy internal constants, still exported
            "_Infinity" =?! T<float>

            "_NaN" =?! T<float>

            "_null" =?! T<obj>

            "_true" =?! T<bool>

            "_false" =?! T<bool>

            "undefined" =?! T<obj>

            "version" =?! T<string>   
        ]

    let MathInstance =
        Class "MathInstance"
        |+> Static [
            "create" =!> !? Config.Type ^-> TSelf
            |> WithComment "Create and configure a math engine."
        ]
        |+> Instance (List.concat [mathOps true; mathProps true])

    let MathClass =
        Class "math"
        |+> Static (
            List.concat [
                [
                    "create" =!> T<obj> * !? Config.Type ^-> MathInstance.Type
                    |> WithComment "Create and configure a math engine."
                    "all" =?! T<obj>
                ]
                mathOps false
                mathProps false
            ]
        )

    Chain
        |+> Instance [
            //algebra
            "derivative" => (SymbolNode + T<string>) * !? DerivativeOption ^-> Chain.Type

            "lsolve" => BaseNumber ^-> Chain.Type

            "lsolveAll" => BaseNumber ^-> Chain.Type

            "lup" => T<unit> ^-> Chain.Type

            "schur" => T<unit> ^-> Chain.Type

            "lusolve" => BaseNumber ^-> Chain.Type

            "qr" => T<unit> ^-> Chain.Type

            "rationalize" => !? (T<bool> + T<obj>) * !? T<bool> ^-> Chain.Type

            "simplify" => !? (T<string * string> + T<string> + T<JavaScript.Function>) ^-> Chain.Type

            "slu" => T<float> * T<float> ^-> Chain.Type

            "usolve" => BaseNumber ^-> Chain.Type

            "usolveAll" => BaseNumber ^-> Chain.Type

            //arithmetic
            "abs" => T<unit> ^-> Chain.Type

            "add" => WithTypes AllValues (fun t -> (t *+ t) ^-> Chain.Type)

            "cbrt" => !? T<bool> ^-> Chain.Type

            "ceil" => T<unit> ^-> Chain.Type

            "cube" => T<unit> ^-> Chain.Type

            "divide" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "dotDivide" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "dotMultiply" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "dotPow" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "exp" => T<unit> ^-> Chain.Type

            "expm1" => T<unit> ^-> Chain.Type

            "fix" => T<unit> ^-> Chain.Type

            "floor" => T<unit> ^-> Chain.Type

            "gcd" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "hypot" => WithTypes AllValues (fun t -> !+ t ^-> Chain.Type)

            "lcm" => WithTypes AllValues (fun t -> !+ t ^-> Chain.Type)

            "log" => WithTypes AllValues (fun t -> !? t ^-> Chain.Type)

            "log10" => T<unit> ^-> Chain.Type

            "log1p" => T<unit> ^-> Chain.Type

            "log2" => T<unit> ^-> Chain.Type

            "mod" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "multiply" => WithTypes AllValues (fun t -> t *+ t ^-> Chain.Type)

            "norm" =>  WithTypes AllValues (fun t -> !? t ^-> Chain.Type)

            "nthRoot" =>  WithTypes AllValues (fun t -> !? t ^-> Chain.Type)

            "nthRoots" =>  WithTypes AllValues (fun t -> !? t ^-> Chain.Type)

            "pow" =>  WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "round" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "sign" => T<unit> ^-> Chain.Type

            "sqrt" => T<unit> ^-> Chain.Type

            "square" => T<unit> ^-> Chain.Type

            "subtract" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "unaryMinus" => T<unit> ^-> Chain.Type

            "unaryPlus" => T<unit> ^-> Chain.Type

            "xgcd" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            //bitwise
            "bitAnd" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "bitNot" => T<unit> ^-> Chain.Type

            "bitOr" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "bitXor" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "leftShift" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "rightArithShift" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "rightLogShift" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            //combinatorics
            "bellNumbers" => T<unit> ^-> Chain.Type

            "catalan" => T<unit> ^-> Chain.Type

            "composition" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "stirlingS2" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            //complex
            "arg" => T<unit> ^-> Chain.Type

            "conj" => T<unit> ^-> Chain.Type

            "im" => T<unit> ^-> Chain.Type

            "re" => T<unit> ^-> Chain.Type

            //geometry
            "distance" => WithTypes Matrices (fun t -> t ^-> Chain.Type)

            "intersect" => WithTypes Matrices (fun t -> t * t * t ^-> Chain.Type)

            //logic
            "and" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "not" => T<unit> ^-> Chain.Type

            "or" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "xor" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            //matrix
            "apply" => T<int> * T<JavaScript.Function> ^-> Chain.Type
            |> ObsoleteWithMessage "Deprecated in math.js 14.2; use MapSlices instead."

            "mapSlices" => T<int> * T<JavaScript.Function> ^-> Chain.Type

            "column" => T<int> ^-> Chain.Type

            "count" => T<unit> ^-> Chain.Type

            "concat" => WithTypes Matrices (fun t -> !+ t ^-> Chain.Type)

            "cross" => WithTypes Matrices (fun t -> t ^-> Chain.Type)

            "ctranspose" => T<unit> ^-> Chain.Type

            "det" => T<unit> ^-> Chain.Type

            "diag" => WithTypes Numbers (fun t -> !? t * !? T<string> ^-> Chain.Type)

            "diff" => !? T<int> ^-> Chain.Type

            "dot" => WithTypes Matrices (fun t -> t ^-> Chain.Type)

            "eigs" => BaseNumber ^-> Chain.Type

            "expm" => T<unit> ^-> Chain.Type

            "filter" => T<JavaScript.Function> + T<string> ^-> Chain.Type

            "flatten" => T<unit> ^-> Chain.Type

            "forEach" => T<JavaScript.Function> ^-> Chain.Type

            "getMatrixDataType" => T<unit> ^-> Chain.Type

            "identity" => T<int> ^-> Chain.Type

            "inv" => T<unit> ^-> Chain.Type

            "kron" => WithTypes Matrices (fun t -> t ^-> Chain.Type)

            "map" => T<JavaScript.Function> ^-> Chain.Type

            "matrixFromColumns" => T<unit> ^-> Chain.Type

            "matrixFromFunction" => ((T<JavaScript.Function> * !? T<string> * !? T<string>) + (T<string> * !? T<string> * T<JavaScript.Function>)) ^-> Chain.Type

            "matrixFromRows" => T<unit> ^-> Chain.Type

            "pinv" => T<unit> ^-> Chain.Type

            "ones" => !+ T<int> ^-> Chain.Type

            "partitionSelect" => T<int> * (T<string> + T<JavaScript.Function>) ^-> Chain.Type

            "range" => T<string> * !? (T<int> + T<bigint>) * !? (T<int> + T<bigint>) * !? (T<int> + T<bigint>) * !? T<bool> ^-> Chain.Type

            "reshape" => !| T<int> ^-> Chain.Type

            "resize" => WithTypes Matrices (fun t -> t * !? (T<int> + T<string>) ^-> Chain.Type)

            "rotate" => BaseNumber * !? (BaseNumber) ^-> Chain.Type

            "rotationMatrix" => !? (BaseNumber) * !? T<string> ^-> Chain.Type

            "row" => T<int> ^-> Chain.Type

            "size" => WithTypes AllValues (fun f -> f ^-> Chain.Type)

            "sort" => T<string> + T<JavaScript.Function> ^-> Chain.Type

            "sqrtm" => T<unit> ^-> Chain.Type

            "squeeze" => T<unit> ^-> Chain.Type

            "subset" => WithTypes Matrices (fun t -> (t + T<string>) * T<int> * !? (t + T<int>) * !? Index ^-> Chain.Type)

            "trace" => T<unit> ^-> Chain.Type

            "transpose" => T<unit> ^-> Chain.Type

            "zeros" => !+ T<int> ^-> Chain.Type

            //probability
            "combinations" => (T<int> + T<bigint>) ^-> Chain.Type

            "combinationsWithRep" => (T<int> + T<bigint>) ^-> Chain.Type

            "factorial" => T<unit> ^-> Chain.Type

            "gamma" => !? T<int> ^-> Chain.Type

            "kldivergence" => WithTypes Matrices (fun t -> t ^-> Chain.Type)

            "multinomial" => !+ (T<int> + T<bigint>) ^-> Chain.Type

            "permutations" => (T<int> + T<bigint>) ^-> Chain.Type

            "pickRandom" => !? T<int> * !? Vector ^-> Chain.Type

            "random" => !? T<int> * !? T<int> ^-> Chain.Type

            "randomInt" => !? T<int> * !? T<int> ^-> Chain.Type

            //relational
            "compare" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "compareNatural" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "compareText" => T<unit> ^-> Chain.Type

            "deepEqual" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "equal" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "equalText" => T<unit> ^-> Chain.Type

            "larger" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "largerEq" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "smaller" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "smallerEq" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            "unequal" => WithTypes AllValues (fun t -> t ^-> Chain.Type)

            //set functions
            "setCartesian" => (BaseNumber) ^-> Chain.Type

            "setDifference" => (BaseNumber) ^-> Chain.Type

            "setDistinct" => T<unit> ^-> Chain.Type

            "setIntersect" => (BaseNumber) ^-> Chain.Type

            "setIsSubset" => (BaseNumber) ^-> Chain.Type

            "setMultiplicity" => (BaseNumber) ^-> Chain.Type

            "setPowerset" => T<unit> ^-> Chain.Type

            "setSize" => T<unit> ^-> Chain.Type

            "setSymDifference" => (BaseNumber) ^-> Chain.Type

            "setUnion" => (BaseNumber) ^-> Chain.Type

            //special
            "erf" => T<unit> ^-> Chain.Type
            
            //statistics
            "mad" => T<unit> ^-> Chain.Type

            "max" => T<unit> ^-> Chain.Type
            
            "mean" => T<unit> ^-> Chain.Type

            "median" => T<unit> ^-> Chain.Type

            "min" => T<unit> ^-> Chain.Type

            "mode" => T<unit> ^-> Chain.Type

            "prod" => T<unit> ^-> Chain.Type

            "quantileSeq" => !+ (T<int> + T<bigint> + Vector) * !? T<bool> ^-> Chain.Type

            "std" => !? T<string> ^-> Chain.Type
            
            "sum" => T<unit> ^-> Chain.Type

            "variance" => T<unit> ^-> Chain.Type 

            //string
            "bin" => !? T<int> ^-> Chain.Type

            "format" => !? T<int> * !? T<JavaScript.Function> ^-> Chain.Type

            "hex" => !? T<int> ^-> Chain.Type

            "oct" => !? T<int> ^-> Chain.Type

            "print" =>  WithTypes AllValues (fun t -> T<string> * !| t * !? T<int> ^-> Chain.Type)

            //trigonometry
            "acos" => T<unit> ^-> Chain.Type
            
            "acosh" => T<unit> ^-> Chain.Type
            
            "acot" => T<unit> ^-> Chain.Type
            
            "acoth" => T<unit> ^-> Chain.Type
            
            "acsc" => T<unit> ^-> Chain.Type
            
            "acsch" => T<unit> ^-> Chain.Type
            
            "asec" => T<unit> ^-> Chain.Type
            
            "asech" => T<unit> ^-> Chain.Type
            
            "asin" => T<unit> ^-> Chain.Type
            
            "asinh" => T<unit> ^-> Chain.Type
            
            "atan" => T<unit> ^-> Chain.Type
            
            "atan2" => WithTypes AllValues (fun t -> t ^-> Chain.Type)
            
            "atanh" => T<unit> ^-> Chain.Type
            
            "cos" => T<unit> ^-> Chain.Type
            
            "cosh" => T<unit> ^-> Chain.Type
            
            "cot" => T<unit> ^-> Chain.Type
            
            "coth" => T<unit> ^-> Chain.Type
            
            "csc" => T<unit> ^-> Chain.Type
            
            "csch" => T<unit> ^-> Chain.Type
            
            "sec" => T<unit> ^-> Chain.Type
            
            "sech" => T<unit> ^-> Chain.Type
            
            "sin" => T<unit> ^-> Chain.Type
            
            "sinh" => T<unit> ^-> Chain.Type
            
            "tan" => T<unit> ^-> Chain.Type
            
            "tanh" => T<unit> ^-> Chain.Type

            //unit
            "to" => (Unit.Type + BaseNumber) ^-> Chain.Type

            "toBest" => !? (T<string> + !| (T<string> + Unit.Type)) * !? T<obj> ^-> Chain.Type

            //fractions
            "num" => T<unit> ^-> Chain.Type

            "den" => T<unit> ^-> Chain.Type

            "bernoulli" => T<unit> ^-> Chain.Type

            //low-level scalar helpers
            "addScalar" => WithTypes ScalarValues (fun t -> t ^-> Chain.Type)

            "subtractScalar" => WithTypes ScalarValues (fun t -> t ^-> Chain.Type)

            "multiplyScalar" => WithTypes ScalarValues (fun t -> t ^-> Chain.Type)

            "divideScalar" => WithTypes ScalarValues (fun t -> t ^-> Chain.Type)

            "equalScalar" => WithTypes ScalarValues (fun t -> t ^-> Chain.Type)

            //utils
            "clone" => T<unit> ^-> Chain.Type

            "hasNumericValue" => T<unit> ^-> Chain.Type

            "isInteger" => T<unit> ^-> Chain.Type
            
            "isNaN" => T<unit> ^-> Chain.Type
            
            "isNegative" => T<unit> ^-> Chain.Type
            
            "isNumeric" => T<unit> ^-> Chain.Type
            
            "isPositive" => T<unit> ^-> Chain.Type
            
            "isPrime" => T<unit> ^-> Chain.Type
            
            "isZero" => T<unit> ^-> Chain.Type

            "numeric" => !? T<string> ^-> Chain.Type

            "nullish" => T<obj> ^-> Chain.Type

            "isBounded" => T<unit> ^-> Chain.Type

            "isFinite" => T<unit> ^-> Chain.Type

            //chain
            "done" => T<unit> ^-> Chain.Type

            "valueOf" => WithTypes AllValues (fun t -> T<unit> ^-> t)

            "toString" => T<unit> ^-> T<string>
        ]
        |> ignore

    let Assembly =
        Assembly [
            Namespace "WebSharper.MathJS" [
                MathClass
                MathInstance
                Index
                Chain
                UnitJSON
                BaseUnit
                Unit
                UnitComponent
                BaseNumber
                Fraction
                Polar
                Schur
                QR
                LU
                MatrixClass
                DenseMatrix
                SparseMatrix
                ImmutableDenseMatrix
                RangeClass
                ResultSet
                Help
                ArgumentsError
                DimensionError
                IndexError
                Complex
                DerivativeOption
                ParenthesisOptions
                ImplicitOptions
                OutputOptions
                Node
                AccessorNode          
                ArrayNode             
                AssignmentNode        
                BlockNode             
                ConditionalNode       
                ConstantNode          
                FunctionAssignmentNode
                FunctionNode          
                IndexNode             
                ObjectNode            
                OperatorNode          
                ParenthesisNode       
                RangeNode
                RelationalNode
                SymbolNode
                Config
                Options
                Parser
                NullValue
                NaNValue
            ]
        ]


[<Sealed>]
type Extension() =
    interface IExtension with
        member x.Assembly = Definition.Assembly

[<assembly: Extension(typeof<Extension>)>]
do ()
