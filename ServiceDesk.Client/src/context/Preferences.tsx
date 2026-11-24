import {createContext,useContext,useReducer,type ReactNode} from 'react';
type Preferences={agent:string;compact:boolean};
type Action={type:'agent';value:string}|{type:'toggleCompact'};
function reducer(state:Preferences,action:Action):Preferences {
 switch(action.type){case 'agent':return {...state,agent:action.value};case 'toggleCompact':return {...state,compact:!state.compact};}
}
const Context=createContext<{state:Preferences;dispatch:React.Dispatch<Action>}|null>(null);
export function PreferencesProvider({children}:{children:ReactNode}){
 const [state,dispatch]=useReducer(reducer,{agent:'Alex',compact:false});
 return <Context.Provider value={{state,dispatch}}>{children}</Context.Provider>;
}
export function usePreferences(){const value=useContext(Context);if(!value)throw new Error('Missing PreferencesProvider');return value;}
