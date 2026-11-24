import {useEffect,useState} from 'react';
export function useDebounce<T>(value:T,delay=250){
 const [debounced,setDebounced]=useState(value);
 useEffect(()=>{
  const timer=window.setTimeout(()=>setDebounced(value),delay);
  // Cleanup prevents an old timer from publishing a stale search value.
  return ()=>window.clearTimeout(timer);
  // LAB F1: replace the dependency array with [] and observe search behaviour.
 },[value,delay]);
 return debounced;
}
