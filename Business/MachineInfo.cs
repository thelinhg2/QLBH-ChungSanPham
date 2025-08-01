using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Management;

namespace Business
{
  public  class MachineInfo
    {
        public string GetVolumeSerial(string strDriveLetter)
        {
            if (strDriveLetter == "" || strDriveLetter == null) strDriveLetter = "C";
            ManagementObject disk = new ManagementObject("win32_logicaldisk.deviceid=\"" + strDriveLetter + ":\"");
            disk.Get();
            return disk["VolumeSerialNumber"].ToString();
        }
        public string GetMACAddress()
        {
            ManagementClass mc = new ManagementClass("Win32_NetworkAdapterConfiguration");
            ManagementObjectCollection moc = mc.GetInstances(); string MACAddress = String.Empty;
            foreach (ManagementObject mo in moc)
            {
                if (MACAddress == String.Empty)
                // only return MAC Address from first card 
                {
                    if ((bool)mo["IPEnabled"] == true)
                        MACAddress = mo["MacAddress"].ToString();
                } mo.Dispose();
            }
            MACAddress = MACAddress.Replace(":", ""); return MACAddress;
        }

        public string GetCPUId()
        {
            string cpuInfo = String.Empty;
            string temp = String.Empty; ManagementClass mc = new ManagementClass("Win32_Processor");
            ManagementObjectCollection moc = mc.GetInstances();
            foreach (ManagementObject mo in moc)
            {
                if (cpuInfo == String.Empty)
                {// only return cpuInfo from first CPU 
                    cpuInfo = mo.Properties["ProcessorId"].Value.ToString();
                }
            } return cpuInfo;
        }
    }
}
