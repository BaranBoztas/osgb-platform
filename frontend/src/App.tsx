import { BrowserRouter, Route, Routes } from 'react-router'
import { AuthProvider } from './auth/AuthProvider'
import { ManagerOnly } from './auth/ManagerOnly'
import { ProtectedLayout } from './auth/ProtectedLayout'
import { ContractPage } from './pages/ContractPage'
import { CustomerPage } from './pages/CustomerPage'
import { CustomersPage } from './pages/CustomersPage'
import { EmployeePage } from './pages/EmployeePage'
import { EmployeesPage } from './pages/EmployeesPage'
import { ExpiringCertificatesPage } from './pages/ExpiringCertificatesPage'
import { LoginPage } from './pages/LoginPage'
import { NewContractPage } from './pages/NewContractPage'
import { NewCustomerPage } from './pages/NewCustomerPage'
import { NotFoundPage } from './pages/NotFoundPage'
import { WorkloadPage } from './pages/WorkloadPage'

export function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route element={<ProtectedLayout />}>
            <Route index element={<ExpiringCertificatesPage />} />
            <Route path="/customers" element={<CustomersPage />} />
            <Route path="/customers/:id" element={<CustomerPage />} />
            <Route path="/contracts/:id" element={<ContractPage />} />
            <Route path="/employees" element={<EmployeesPage />} />
            <Route path="/employees/:id" element={<EmployeePage />} />
            <Route path="/workload" element={<WorkloadPage />} />
            <Route element={<ManagerOnly />}>
              <Route path="/customers/new" element={<NewCustomerPage />} />
              <Route path="/customers/:id/contracts/new" element={<NewContractPage />} />
            </Route>
          </Route>
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  )
}
