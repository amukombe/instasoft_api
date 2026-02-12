namespace PaymentsAPI.Shared.Classes
{
    public enum TransactionType
    {
        T2W,
        W2T,
        W2B
    }

    public class Transaction
    {
        string transactionId, merchantid, walletId,phone, fromAccount, toAccount, currencyCode, fromnetwork,tonetwork,tranType,paymentType,narration;
        decimal amount,charge;

        public string TransactionId
        {
            get
            {
                return transactionId;
            }

            set
            {
                transactionId = value;
            }
        }


        public string MerchantId
        {
            get
            {
                return merchantid;
            }

            set
            {
                merchantid = value;
            }
        }

        public string WalletId
        {
            get
            {
                return walletId;
            }

            set
            {
                walletId = value;
            }
        }
        public string Phone
        {
            get
            {
                return phone;
            }

            set
            {
                phone = value;
            }
        }
        public string FromAccount
        {
            get
            {
                return fromAccount;
            }

            set
            {
                fromAccount = value;
            }
        }
        public decimal Amount
        {
            get
            {
                return amount;
            }

            set
            {
                amount = value;
            }
        }
        public decimal TranCharge
        {
            get
            {
                return charge;
            }

            set
            {
                charge = value;
            }
        }
        public string ToAccount
        {
            get
            {
                return toAccount;
            }

            set
            {
                toAccount = value;
            }
        }

        public string CurrencyCode
        {
            get
            {
                return currencyCode;
            }

            set
            {
                currencyCode = value;
            }
        }


        public string Narration
        {
            get
            {
                return narration;
            }

            set
            {
                narration = value;
            }
        }

        public string TranType
        {
            get
            {
                return tranType;
            }

            set
            {
                tranType = value;
            }
        }
        public string PaymentType
        {
            get
            {
                return paymentType;
            }

            set
            {
                paymentType = value;
            }
        }
        public string FromNetwork
        {
            get
            {
                return fromnetwork;
            }

            set
            {
                fromnetwork = value;
            }
        }

        public string ToNetwork
        {
            get
            {
                return tonetwork;
            }

            set
            {
                tonetwork = value;
            }
        }


    }
}
