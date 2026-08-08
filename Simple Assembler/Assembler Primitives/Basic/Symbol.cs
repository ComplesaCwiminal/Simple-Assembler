using Simple_Assembler.Assembler_Primitives.Exceptions;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Basic
{
    public record Symbol : IValue
    {
        public ValidOperations ValidOperations { get; internal init; } = ValidOperations.Read;

        public virtual bool HasValue { get; internal set; } = false;
        public ByteConvertible<object>? Value { get; internal set; } = null;

        public virtual string Mnemonic { get; init {
                if (value.Count(IValue.valueSymbol) > 1 || value.Count(IValue.addressSymbol) > 1)
                {
                    throw new UnknownOperandValueException(value);
                }

                if (value.Contains(IValue.valueSymbol) && !value.StartsWith(IValue.valueSymbol) || value.Contains(IValue.addressSymbol) && !value.StartsWith(IValue.addressSymbol))
                {
                    throw new UnknownOperandValueException(value);
                }

                field = value; 
            } } = string.Empty;

        public virtual ByteConvertible<object> Address { get; internal set; } = 0; // Can change unlike a lot of others because symbols may only resolve after a pass

        public virtual uint SymbolLength { get; internal set; } = (uint)0;
        public bool IsSymbol { get; private init; } = true;

        public Action onSymbolResolve = () => { };

        public virtual string GetLabel()
        {
            if (Mnemonic.StartsWith(IValue.valueSymbol) || Mnemonic.StartsWith(IValue.valueSymbol))
            {

            }

            return Mnemonic;
        }
        // Technically doesn't truly exist. Complicated
        public bool IsUsageValid(IOperation operation, IValue[] values)
        {
            return HasValue;
        }

        internal void ResolveHeader(ByteConvertible address)
        {
            if (!HasValue)
            {
                Address = address;
                HasValue = true;
            }
        }

        public virtual void ResolveSymbol(ByteConvertible address, ByteConvertible? value = null)
        {
            if (!HasValue) {
                if (value == null)
                {
                    // This implementation doesn't allow null here
                    throw new ArgumentNullException(nameof(value));
                }
                ResolveHeader(address);
                Value = (ByteConvertible<object>)value;
                SymbolLength = value?.Length ?? throw new ArgumentNullException(nameof(value));
                onSymbolResolve();
            }
        }

        internal void CheckValuePrereq()
        {
            if (!HasValue)
            {
                throw new UndefinedSymbolException("Attempted to use symbol before it was resolved!", this);
            }
        }

        public virtual ByteConvertible GetValue(bool preferAddress = false)
        {
            CheckValuePrereq();
            if (Mnemonic.StartsWith(IValue.addressSymbol)) 
            {
                return Address;
            }


            if (Value.Value.IsCollection)
            {
                var idx = 0;
                if (Mnemonic.Length > 3)
                {
                    // Check if the label contains an indexer
                    if (Mnemonic.Contains('['))
                    {
                        var finalThree = Mnemonic.Substring(Mnemonic.IndexOf('['));
                        if (finalThree.StartsWith('[') && finalThree.EndsWith(']'))
                        {
                            var idxStr = Mnemonic[^finalThree.Length..^1];
                            try
                            {
                                idx = int.Parse(idxStr);
                            }
                            catch
                            {
                                throw new SymbolIndexingException("Unable to parse Index!", idxStr);
                            }
                        }
                    }
                }
                if(preferAddress) { return Address; }
                // Values are indexed if they cannot be represented in one IMM (or are a string)
                return Value.GetValueOrDefault().ConvertToBytes()[idx];
            }
            return Value.GetValueOrDefault();
        }

        public override string ToString()
        {
            if (HasValue)
            {
                return $"Symbol: {Mnemonic} - Defined at: 0x{Convert.ToHexString(Address.ConvertToBytes(2))} | Value: {Convert.ToHexString(GetValue().ConvertToBytes() ?? [])}";
            } else
            {

                return $"Symbol: {Mnemonic} - Defined at: UNKNOWN | Symbol Undefined!";
            }
        }
    }
}
