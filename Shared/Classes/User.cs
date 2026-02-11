namespace PaymentsAPI.Shared.Classes
{
    public class User
    {
        string firstName, lastName, fullname, email, phoneNumber, password, userid, roleid,walletid, roleName, userAddress, createdBy, status;
        bool resetpassword, ispasswordexpired, isActive,isvalidUser;
        decimal walletbalance;

        public string FirstName
        {
            get
            {
                return firstName;
            }

            set
            {
                firstName = value;
            }
        }


        public string LastName
        {
            get
            {
                return lastName;
            }

            set
            {
                lastName = value;
            }
        }

        public string FullName
        {
            get
            {
                return fullname;
            }

            set
            {
                fullname = value;
            }
        }

        public string Email
        {
            get
            {
                return email;
            }

            set
            {
                email = value;
            }
        }

        public string PhoneNumber
        {
            get
            {
                return phoneNumber;
            }

            set
            {
                phoneNumber = value;
            }
        }

        public string Password
        {
            get
            {
                return password;
            }

            set
            {
                password = value;
            }
        }

        public string UserId
        {
            get
            {
                return userid;
            }

            set
            {
                userid = value;
            }
        }

        public string WalletId
        {
            get
            {
                return walletid;
            }

            set
            {
                walletid = value;
            }
        }

        public string RoleId
        {
            get
            {
                return roleid;
            }

            set
            {
                roleid = value;
            }
        }

        public bool Resetpassword
        {
            get
            {
                return resetpassword;
            }

            set
            {
                resetpassword = value;
            }
        }

        public bool Ispasswordexpired
        {
            get
            {
                return ispasswordexpired;
            }

            set
            {
                ispasswordexpired = value;
            }
        }

        public bool IsActive
        {
            get
            {
                return isActive;
            }

            set
            {
                isActive = value;
            }
        }

        public bool IsvalidUser
        {
            get
            {
                return isvalidUser;
            }

            set
            {
                isvalidUser = value;
            }
        }

        public string UserAddress
        {
            get
            {
                return userAddress;
            }

            set
            {
                userAddress = value;
            }
        }

        public string UserROleName
        {
            get
            {
                return roleName;
            }

            set
            {
                roleName = value;
            }
        }

        public string CreatedBy
        {
            get
            {
                return createdBy;
            }

            set
            {
                createdBy = value;
            }
        }

        public string Status
        {
            get
            {
                return status;
            }

            set
            {
                status = value;
            }
        }

        public Decimal WalletBalance
        {
            get
            {
                return walletbalance;
            }

            set
            {
                walletbalance = value;
            }
        }
    }
}
