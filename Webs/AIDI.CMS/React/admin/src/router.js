import React from "react";
import { RouterProvider, createBrowserRouter, Navigate } from 'react-router-dom';

import { SignInPage, NotFoundPage, DashboardPage, BannerPage, AddOrEditBannerPage, CategoryPage, AddOrEditCategoryPage, UserPage, ConfigPage, ViewUserPage, StoryPage } from "./pages";
import { routeConstants } from "./constants/routeContants";
import LayoutComponent from "./components/layouts";

const router = createBrowserRouter([
    {
        path: routeConstants.default,
        index: true,
        element: <Navigate to={routeConstants.base} />
    },
    {
        path: routeConstants.base,
        element: <LayoutComponent />,
        children: [
            {
                path: "",
                element: <DashboardPage />,
            },
            {
                path: routeConstants.banner,
                element: <BannerPage />,
            },
            {
                path: routeConstants.addOrEditBanner,
                element: <AddOrEditBannerPage />,
            },
            {
                path: routeConstants.category,
                element: <CategoryPage />,
            },
            {
                path: routeConstants.addOrEditCategory,
                element: <AddOrEditCategoryPage />,
            },
            {
                path: routeConstants.user,
                element: <UserPage />,
            },
            {
                path: routeConstants.config,
                element: <ConfigPage />,
            },
            {
                path: routeConstants.viewUser,
                element: <ViewUserPage />,
            },
            {
                path: routeConstants.story,
                element: <StoryPage />,
            },
        ],
    },
    {
        path: routeConstants.signIn,
        element: <SignInPage />,
    },
    {
        path: routeConstants.notFound,
        element: <NotFoundPage />,
    },
    {
        path: "",
        element: <NotFoundPage />,
    },
], {

});

const RouterComponent = () => {
    return (
        <RouterProvider router={router} fallbackElement={<></>} />
    );
}

export default RouterComponent;