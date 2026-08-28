using LSI_CS_Assembly.VISA;

namespace FAN_IO_Pad
{
    public class FAN_IO : VISA_Instrument
    {
        public void SetModeOutput(bool mode)
        {
            Set_Pin1(mode);
            Set_Pin2(mode);
            Set_Pin3(mode);
            Set_Pin4(mode);
        }
        public string Set_Pin1(bool v)
        {
            if (v)
            {
                return Dev_Set("GPIO:PIN1 1\n");
            }
            return Dev_Set("GPIO:PIN1 0\n");
        }

        public string Set_Pin2(bool v)
        {
            if (v)
            {
                return Dev_Set("GPIO:PIN2 1\n");
            }
            return Dev_Set("GPIO:PIN2 0\n");
        }

        public string Set_Pin3(bool v)
        {
            if (v)
            {
                return Dev_Set("GPIO:PIN3 1\n");
            }
            return Dev_Set("GPIO:PIN3 0\n");
        }

        public string Set_Pin4(bool v)
        {
            if (v)
            {
                return Dev_Set("GPIO:PIN4 1\n");
            }
            return Dev_Set("GPIO:PIN4 0\n");
        }

        public string Set_Fan(bool v)
        {
            if (v)
            {
                return Dev_Set("FAN 1\n");
            }
            return Dev_Set("FAN 0\n");
        }

        public string Get_Pin1()
        {
            return Dev_Set("GPIO:PIN1?\n");
        }

        public string Get_Pin2()
        {
            return Dev_Set("GPIO:PIN2?\n");
        }

        public string Get_Pin3()
        {
            return Dev_Set("GPIO:PIN3?\n");
        }

        public string Get_Pin4()
        {
            return Dev_Set("GPIO:PIN4?\n");
        }

        public string Get_Fan()
        {
            return Dev_Set("FAN?\n");
        }
        
    }
}



