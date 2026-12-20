import { lazy, Suspense } from 'react'
import { Navigate, Route, Routes } from 'react-router-dom'
import { hasAnyRole, useAuth } from './auth/authContext'
import { RequireRole } from './auth/guards'
import { CandidateLayout, PublicLayout, StaffLayout } from './components/Layouts'
import { LinkButton, Loading } from './components/ui'
import { ActivatePage } from './pages/public/ActivatePage'
import { LandingPage } from './pages/public/LandingPage'
import { LoginPage } from './pages/public/LoginPage'
import { AdminDepartmentsPage, AdminEmployeesPage, AdminRolesPage } from './pages/staff/AdminPages'
import { ApplicationCreatePage, ApplicationsListPage } from './pages/staff/ApplicationsPages'
import { CandidateCreatePage, CandidateDetailPage, CandidatesListPage } from './pages/staff/CandidatesPages'
import { VacancyCreatePage, VacanciesListPage } from './pages/staff/VacanciesPages'
import { ProfilePage } from './pages/shared/ProfilePage'
import { MyApplicationDetailPage, MyApplicationsPage, MyDocumentsPage } from './pages/candidate/CabinetPages'

const ApplicationDetailPage = lazy(() => import('./pages/staff/ApplicationDetailPage').then(m => ({ default: m.ApplicationDetailPage })))
const VacancyDetailPage = lazy(() => import('./pages/staff/VacancyDetailPage').then(m => ({ default: m.VacancyDetailPage })))
const ReportsPage = lazy(() => import('./pages/staff/ReportsPage'))

function StaffHome() {
  const { user } = useAuth()
  const target = hasAnyRole(user, ['Admin', 'Recruiter']) ? 'vacancies' : 'applications'
  return <Navigate to={target} replace />
}

function NotFound() {
  return (
    <div className="container-narrow center-page">
      <h1 className="page-title">Страница не найдена</h1>
      <p className="muted">Проверьте адрес или вернитесь на главную.</p>
      <LinkButton to="/">На главную</LinkButton>
    </div>
  )
}

export default function App() {
  return (
    <Routes>
      <Route element={<PublicLayout />}>
        <Route index element={<LandingPage />} />
        <Route path="login" element={<LoginPage />} />
        <Route path="activate" element={<ActivatePage />} />
        <Route path="invite/:token" element={<ActivatePage />} />
      </Route>

      <Route path="app" element={<RequireRole allow="staff" />}>
        <Route element={<StaffLayout />}>
          <Route index element={<StaffHome />} />
          <Route element={<RequireRole allow={['Admin', 'Recruiter']} />}>
            <Route path="vacancies" element={<VacanciesListPage />} />
            <Route path="vacancies/new" element={<VacancyCreatePage />} />
            <Route path="vacancies/:vacancyId" element={<Suspense fallback={<Loading />}><VacancyDetailPage /></Suspense>} />
            <Route path="candidates" element={<CandidatesListPage />} />
            <Route path="candidates/new" element={<CandidateCreatePage />} />
            <Route path="candidates/:candidateId" element={<CandidateDetailPage />} />
            <Route path="applications/new" element={<ApplicationCreatePage />} />
            <Route
              path="reports"
              element={
                <Suspense fallback={<Loading />}>
                  <ReportsPage />
                </Suspense>
              }
            />
          </Route>
          <Route path="applications" element={<ApplicationsListPage />} />
          <Route path="applications/:applicationId" element={<Suspense fallback={<Loading />}><ApplicationDetailPage /></Suspense>} />
          <Route element={<RequireRole allow={['Admin']} />}>
            <Route path="admin/departments" element={<AdminDepartmentsPage />} />
            <Route path="admin/employees" element={<AdminEmployeesPage />} />
            <Route path="admin/roles" element={<AdminRolesPage />} />
          </Route>
          <Route path="profile" element={<ProfilePage />} />
        </Route>
      </Route>

      <Route path="cabinet" element={<RequireRole allow="candidate" />}>
        <Route element={<CandidateLayout />}>
          <Route index element={<MyApplicationsPage />} />
          <Route path="applications/:applicationId" element={<MyApplicationDetailPage />} />
          <Route path="documents" element={<MyDocumentsPage />} />
          <Route path="profile" element={<ProfilePage />} />
        </Route>
      </Route>

      <Route path="*" element={<NotFound />} />
    </Routes>
  )
}