#### The console writes messages from each logging level once per second

```
while (await timer.WaitForNextTickAsync())
    {
        Log.Verbose("Demo log: Verbose");
        Log.Debug("Demo log: Debug");
        Log.Information("Demo log: Information");
        Log.Warning("Demo log: Warning");
        Log.Error("Demo log: Error");
        Log.Fatal("Demo log: Fatal");
    }
```


* **GET** ```http://localhost:5000/loglevel``` for get current log level

* **POST** ```http://localhost:5000/loglevel``` for change log level
    ```
    {
    "level":"Error" //or other log level
    }
    ```


