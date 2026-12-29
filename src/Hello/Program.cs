// Always UTF-8 (without a byte order mark), whatever the system's default: the app says "Adiós".
Console.OutputEncoding = new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
return Hello.App.Run(args, Console.Out, Console.Error);
