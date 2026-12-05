using System;
using AllAboard.System.Utility;

void Check(bool result, string name) { if (!result) throw new Exception(name); }
Check(!BoardingDeadline.IsExceeded(100, 200, 0), "future departure must not time out");
Check(!BoardingDeadline.IsExceeded(200, 200, 0), "departure frame is not late");
Check(BoardingDeadline.IsExceeded(201, 200, 0), "zero-minute cap");
Check(!BoardingDeadline.IsExceeded(100000, 0, 0), "unscheduled departure");
Check(!BoardingDeadline.IsExceeded(282, 100, 1), "one minute below threshold");
Check(BoardingDeadline.IsExceeded(283, 100, 1), "one minute above threshold");
Check(!BoardingDeadline.IsExceeded(16484, 100, 90), "strict boundary");
Check(BoardingDeadline.IsExceeded(16485, 100, 90), "past strict boundary");
Check(BoardingDeadline.IsExceeded(200, uint.MaxValue - 10, 1), "wrapped past departure");
Check(!BoardingDeadline.IsExceeded(uint.MaxValue - 10, 200, 0), "future departure across wrap");
Console.WriteLine("PASS 10 boarding deadline cases");
