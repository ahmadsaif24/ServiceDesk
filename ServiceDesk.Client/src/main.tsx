import {createRoot} from 'react-dom/client';
import {Provider} from 'react-redux';
import {store} from './store';
import {PreferencesProvider} from './context/Preferences';
import App from './App';
import './style.css';
createRoot(document.getElementById('root')!).render(<Provider store={store}><PreferencesProvider><App/></PreferencesProvider></Provider>);
