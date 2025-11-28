import React, { Component } from 'react';

import './index.css';

class AddOrEditCategoryPage extends Component {
    render() {
        return (
            <div className='add-or-edit-category-page'>
                <h3 className='add-or-edit-category-page-title'>Thêm danh mục</h3>
                <div className='add-or-edit-category-form'>
                    <div className='add-or-edit-category-form-item'>
                        <label className='add-or-edit-category-form-item-label' style={{
                            marginRight: '0.5rem'
                        }}>Tiêu đề</label>
                        <input className='add-or-edit-category-form-item-input-text' type='text' />
                    </div>
                    <div className='add-or-edit-category-form-item'>
                        <label className='add-or-edit-category-form-item-label' style={{
                            marginRight: '0.5rem'
                        }}>Thứ tự hiển thị</label>
                        <input className='add-or-edit-category-form-item-input-number' type='number' />
                    </div>
                    <div className='add-or-edit-category-form-item'>
                        <input className='add-or-edit-category-form-item-checkbox' type='checkbox' />
                        <label className='add-or-edit-category-form-item-label' style={{
                            marginLeft: '0.5rem'
                        }}>Hiển thị</label>
                    </div>
                    <div className='add-or-edit-category-form-function'>
                        <a href='#' className='add-or-edit-category-form-function-submit'>Cập nhật</a>
                    </div>
                </div>
            </div>
        );
    }
}

export default AddOrEditCategoryPage;