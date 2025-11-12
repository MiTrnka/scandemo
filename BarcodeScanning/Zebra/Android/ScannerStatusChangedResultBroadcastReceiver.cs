using Android.Content;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kodys.Maui.BarcodeScanning.Zebra.Android
{
    [BroadcastReceiver]
    internal class ScannerStatusChangedResultBroadcastReceiver : BroadcastReceiver
    {
        public override void OnReceive(Context? context, Intent? intent)
        {
            if (intent != null && intent.Action == "com.symbol.datawedge.api.RESULT_ACTION")
            {
                var cmdId = intent.GetStringExtra("COMMAND_IDENTIFIER");
                var result = intent.GetStringExtra("RESULT"); 
                var cmd = intent.GetStringExtra("COMMAND");

                var info = intent.GetBundleExtra("RESULT_INFO");
                var code = info?.GetString("RESULT_CODE");
            }
        }
    }
}
