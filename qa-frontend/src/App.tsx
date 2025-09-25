import { Provider } from 'react-redux'
import { store } from './store/store'
import AppRouter from './components/AppRouter'
import { BrowserRouter } from 'react-router-dom'

function App() {
  return (
    <Provider store={store}>
      <BrowserRouter>
        <AppRouter />
      </BrowserRouter>
    </Provider>
  )
}

export default App;