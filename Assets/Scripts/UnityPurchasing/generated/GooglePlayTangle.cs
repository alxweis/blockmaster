// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("w/kjLUk6t03U9vDyRW8ZETfjgrYVdEpXTd/dcxCVfN9OLfJlfoydcemfHgwkGN55Ixi+bsvaDhDJ4tcbynj72Mr3/PPQfLJ8Dff7+/v/+vlF7YMdcKGqPWVcfAMte63KnANfFpM+k3cLVCIFE5+spllUAnH6i7bN0X1KyviJckaUwgtk+m2skbex39q+gomhDT+st8gxZSIoIrkljmpnge3X8XKOY4MEW6lAkVKF2V2ZzA9C/5qRkudFeS/WbqU+uZK/vK/2Ala8XkzYThoU8t1gbYMlqcWFcbwDc3j79frKePvw+Hj7+/pp0438hIMs2eZyC5qHv+ou0YPm6HfXaPBG0cLY0Y8/nxxPhEf9yFzyS6+I7PFkrB9WYdwFQTHDqfj5+/r7");
        private static int[] order = new int[] { 7,12,9,7,5,11,13,8,10,9,10,12,13,13,14 };
        private static int key = 250;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
