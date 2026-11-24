import {configureStore} from '@reduxjs/toolkit';
import {useDispatch,useSelector} from 'react-redux';
import tickets from './features/tickets';
export const store=configureStore({reducer:{tickets}});
export type RootState=ReturnType<typeof store.getState>;
export type AppDispatch=typeof store.dispatch;
export const useAppDispatch=useDispatch.withTypes<AppDispatch>();
export const useAppSelector=useSelector.withTypes<RootState>();
