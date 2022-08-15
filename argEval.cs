

namespace argEvaluation
{
    public class argParameter{
        public string Option {get; init;}
        public char ShortOption {get; init;}
        public string Description {get; init;}
        public Action DetectionCallback {get; init;}

        public argParameter(string option, Action callback) : this(option, '\0', callback){}
        public argParameter(char shortOption, Action callback) : this(string.Empty, shortOption, callback){}
        public argParameter(string option, char shortOption, Action callback) : this(option, shortOption, string.Empty, callback){}
        public argParameter(string option, string description, Action callback) : this(option, '\0', description, callback){}
        public argParameter(char shortOption, string description, Action callback) : this(string.Empty, shortOption, description, callback){}
        public argParameter(string option, char shortOption, string description, Action callback){
            Option = option;
            ShortOption = shortOption;
            Description = description;
            DetectionCallback = callback;
        }

        protected argParameter(string option, char shortOption, string description) : this(option, shortOption, description, null){}

        public virtual int Detected(ReadOnlySpan<string> args){
            if(DetectionCallback is not null){
                DetectionCallback();
            }
            return 0;
        }

        protected static IConvertible converter<S>(string data) where S : IConvertible{
            // DateTime, Char, String
            if(typeof(S) == typeof(Boolean)){
                return Convert.ToBoolean(data);
            }else if(typeof(S) == typeof(SByte)){
                return Convert.ToSByte(data);
            }else if(typeof(S) == typeof(Byte)){
                return Convert.ToByte(data);
            }else if(typeof(S) == typeof(Int16)){
                return Convert.ToInt16(data);
            }else if(typeof(S) == typeof(UInt16)){
                return Convert.ToUInt16(data);
            }else if(typeof(S) == typeof(Int32)){
                return Convert.ToInt32(data);
            }else if(typeof(S) == typeof(UInt32)){
                return Convert.ToUInt32(data);
            }else if(typeof(S) == typeof(Int64)){
                return Convert.ToInt64(data);
            }else if(typeof(S) == typeof(UInt64)){
                return Convert.ToUInt64(data);
            }else if(typeof(S) == typeof(Single)){
                return Convert.ToSingle(data);
            }else if(typeof(S) == typeof(Double)){
                return Convert.ToDouble(data);
            }else if(typeof(S) == typeof(Decimal)){
                return Convert.ToDecimal(data);
            }else if(typeof(S) == typeof(DateTime)){
                return Convert.ToDateTime(data);
            }else if(typeof(S) == typeof(Char)){
                return Convert.ToChar(data);
            }else if(typeof(S) == typeof(String)){
                return data;
            }
            return null;
        }
    }
    public class argParameter<T> : argParameter where T : IConvertible{
        public Action<T> Callback { get; init; }
        public argParameter(string option, Action<T> callback) : this(option, '\0', callback){}
        public argParameter(char shortOption, Action<T> callback) : this(string.Empty, shortOption, callback){}
        public argParameter(string option, char shortOption, Action<T> callback) : this(option, shortOption, string.Empty, callback){}
        public argParameter(string option, string description, Action<T> callback) : this(option, '\0', description, callback){}
        public argParameter(char shortOption, string description, Action<T> callback) : this(string.Empty, shortOption, description, callback){}
        public argParameter(string option, char shortOption, string description, Action<T> callback) : base(option, shortOption, description){
            Callback = callback;
        }
        public override int Detected(ReadOnlySpan<string> args)
        {
            if(args.Length >= 1){
                Callback((T)converter<T>(args[0]));
            }
            return 1;
        }
    }
    public class argParameter<T, U> : argParameter where T : IConvertible 
                                                   where U : IConvertible{
        public Action<T, U> Callback { get; init; }
        public argParameter(string option, Action<T, U> callback) : this(option, '\0', callback){}
        public argParameter(char shortOption, Action<T, U> callback) : this(string.Empty, shortOption, callback){}
        public argParameter(string option, char shortOption, Action<T, U> callback) : this(option, shortOption, string.Empty, callback){}
        public argParameter(string option, string description, Action<T, U> callback) : this(option, '\0', description, callback){}
        public argParameter(char shortOption, string description, Action<T, U> callback) : this(string.Empty, shortOption, description, callback){}
        public argParameter(string option, char shortOption, string description, Action<T, U> callback) : base(option, shortOption, description){
            Callback = callback;
        }
        public override int Detected(ReadOnlySpan<string> args)
        {
            if(args.Length >= 2){
                Callback((T)converter<T>(args[0]), (U)converter<U>(args[1]));
            }
            return 2;
        }
    }
    public class argEval : List<argParameter>
    {
        public void ShowHelp(){

        }

        public void Evaluate(string[] args){
            Evaluate((ReadOnlySpan<string>)args);
        }

        public void Evaluate(ReadOnlySpan<string> args){
            if(args.Length < 1){
                return;
            }

            if(args[0].StartsWith("--") && char.IsLetterOrDigit(args[0][2])){
                EvaluateLongOptions(args);
            }else if(args[0].StartsWith("-") && char.IsLetterOrDigit(args[0][1])){
                EvaluateShortOptions(args);
            }else{
                Console.Error.WriteLine($"Detected illegal option: {args[0]}");
                Evaluate(args.Slice(1));
            }
        }

        private void EvaluateLongOptions(ReadOnlySpan<string> args){
            var search = args[0].Substring(2);
            var found = this.Where(x => x.Option == search);

            if(found.Count() == 0){
                Console.Error.WriteLine($"Detected unknown option: {args[0]}");
                Evaluate(args.Slice(1));
            }else if(found.Count() == 1){
                var count = found.First().Detected(args.Slice(1));
                Evaluate(args.Slice(1 +count));
            }else{
                Console.Error.WriteLine($"Multiple definitions for option: {args[0]}");
                Evaluate(args.Slice(1));
            }
        }
        private void EvaluateShortOptions(ReadOnlySpan<string> args){
            var search = args[0][1];
            var found = this.Where(x => x.ShortOption == search);

            if(found.Count() == 0){
                Console.Error.WriteLine($"Detected unknown option: {args[0]}");
                Evaluate(args.Slice(1));
            }else if(found.Count() == 1){
                var count = found.First().Detected(args.Slice(1));
                Evaluate(args.Slice(1 +count));
            }else{
                Console.Error.WriteLine($"Multiple definitions for option: {args[0]}");
                Evaluate(args.Slice(1));
            }
        }
    }
}