import React, { Component } from 'react';

import './index.css';

class AddOrEditBannerPage extends Component {
    render() {
        return (
            <div className='add-or-edit-banner-page'>
                <h3 className='add-or-edit-banner-page-title'>Thêm Banner</h3>
                <div className='add-or-edit-banner-form'>
                    <div className='add-or-edit-banner-form-item'>
                        <label className='add-or-edit-banner-form-item-label' style={{
                            display: 'block',
                            marginBottom: '0.5rem'
                        }}>Hình ảnh</label>
                        <img className='add-or-edit-banner-form-item-thumbnail' src='https://wallpaperswide.com/download/beautiful-wallpaper-1920x1080.jpg' />
                        <a href='#' className='add-or-edit-banner-form-item-choose-thumbnail'>Chọn ảnh</a>
                    </div>
                    <div className='add-or-edit-banner-form-item'>
                        <label className='add-or-edit-banner-form-item-label' style={{
                            marginRight: '0.5rem'
                        }}>Thứ tự hiển thị</label>
                        <input className='add-or-edit-banner-form-item-input-number' type='number' />
                    </div>
                    <div className='add-or-edit-banner-form-item'>
                        <input className='add-or-edit-banner-form-item-checkbox' type='checkbox' />
                        <label className='add-or-edit-banner-form-item-label' style={{
                            marginLeft: '0.5rem'
                        }}>Hiển thị</label>
                    </div>
                    <div className='add-or-edit-banner-form-function'>
                        <a href='#' className='add-or-edit-banner-form-function-submit'>Cập nhật</a>
                    </div>
                </div>
            </div>
        );
    }
}

export default AddOrEditBannerPage;