
export type PortfolioType = 'Basic' | 'Plus' | 'Premium';
export type CreditCardStatus = 'Active' | 'Blocked' | 'Delinquent' | 'Closed';
export type LienStatus = 'Active' | 'Released';

export interface Customer {
  id: string;
  name: string;
  portfolioCount: number;
}

export interface PortfolioSummary {
  id: string;
  customerId: string;
  customerName: string;
  portfolioType: PortfolioType;
  totalValue: number;
  lienAmount: number;
  availableValue: number;
  isFrozen: boolean;
}

export interface Lien {
  id: string;
  creditCardId: string;
  amount: number;
  status: LienStatus;
  createdAt: string;
}

export interface CreditCardSummary {
  id: string;
  maskedCardNumber: string;
  portfolioId: string;
  portfolioType: PortfolioType;
  creditLimit: number;
  utilizedAmount: number;
  remainingCredit: number;
  status: CreditCardStatus;
  isAtRisk: boolean;
}

export interface PortfolioDetails {
  portfolio: PortfolioSummary;
  liens: Lien[];
  creditCards: CreditCardSummary[];
}

export interface CreditCardDetails {
  id: string;
  maskedCardNumber: string;
  creditLimit: number;
  utilizedAmount: number;
  remainingCredit: number;
  status: CreditCardStatus;
  isAtRisk: boolean;
  fullyUtilizedAt: string | null;
  createdAt: string;
  portfolio: PortfolioSummary;
  lien: Lien;
}

export interface CardTransaction {
  id: string;
  amount: number;
  utilizedAmountAfter: number;
  createdAt: string;
}

export interface IssueCreditCardRequest {
  portfolioId: string;
  lienAmount: number;
}

export interface IssueCreditCardResult {
  creditCardId: string;
  lienId: string;
  maskedCardNumber: string;
  creditLimit: number;
}

export interface UseCreditCardResult {
  creditCardId: string;
  amount: number;
  utilizedAmount: number;
  remainingCredit: number;
  isAtRisk: boolean;
}

export interface CloseCreditCardResult {
  creditCardId: string;
  status: CreditCardStatus;
  releasedLienId: string;
  portfolioAvailableValue: number;
}

export interface RedeemPortfolioResult {
  portfolioId: string;
  redeemedAmount: number;
  totalValue: number;
  lienAmount: number;
  availableValue: number;
}

export interface DelinquencyRunResult {
  candidateCount: number;
  markedDelinquentCount: number;
  failedCount: number;
}
