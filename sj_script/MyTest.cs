/************************************************************
************************************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.Rendering.PostProcessing;

/************************************************************
************************************************************/
public class MyTest : MonoBehaviour
{
	/****************************************
	****************************************/
	PostProcessVolume	postprocess_volume_;
	PostProcessProfile	postprocess_profile_;
	
	[SerializeField] PostProcessProfile	postprocess_profile_exchange_;
	
	/****************************************
	****************************************/
	
	/******************************
	******************************/
    void Start()
    {
		Debug.Log("PostProcessProfile : " + Resources.FindObjectsOfTypeAll(typeof(PostProcessProfile)).Length);
		
		postprocess_volume_		= GetComponent<PostProcessVolume>();
		// postprocess_profile_	= postprocess_volume_.sharedProfile;
		postprocess_profile_	= postprocess_volume_.profile;
		
		Debug.Log("PostProcessProfile : " + Resources.FindObjectsOfTypeAll(typeof(PostProcessProfile)).Length);
    }
	
	/******************************
	******************************/
    void Update()
    {
        if( Input.GetKeyDown(KeyCode.T) ){
			Func_T();
		}else if( Input.GetKeyDown(KeyCode.A) ){
			Func_A();
		}
    }
	
	/******************************
	******************************/
    void Func_A()
    {
		// postprocess_volume_.enabled = false;
		
		// postprocess_volume_.profile = postprocess_profile_exchange_;
		
		/********************
		AddSettings(), RemoveSettings()
		は使わない
		********************/
		// postprocess_profile_.AddSettings<DepthOfField>();
		// postprocess_profile_.RemoveSettings<Bloom>();
	}
	
	/******************************
	******************************/
    void Func_T()
    {
		/********************
		********************/
		Bloom bloom;
		/*
		if( postprocess_profile_.HasSettings<Bloom>() ){
			bloom = postprocess_profile_.GetSetting<Bloom>();
			
		}
		*/
		
		// if( postprocess_profile_.TryGetSettings<Bloom>(out bloom)){
		if( postprocess_profile_.TryGetSettings(out bloom)){
			/********************
			bloom.intensityの値を変更
			->	bloom.intensityのcheck boxは自動的にonになる
			********************/
			// bloom.intensity.value = 3.0f;
			bloom.intensity.Override(3.0f);
			
			/********************
			bloom.intensityのcheck box
			********************/
			bloom.intensity.overrideState = false;
			
			/********************
			bloomのcheck box
			********************/
			// bloom.active = false;
			
			/********************
			bloomのon/off
			********************/
			bloom.enabled.Override(false);
		}
		
		/********************
		********************/
		Grain grain;
		
		if( postprocess_profile_.TryGetSettings(out grain)){
			grain.lumContrib.Override(0.5f);
		}
	}
	
	/******************************
	******************************/
    void OnDestroy()
    {
		// DestroyImmediate(postprocess_profile_);
		Destroy(postprocess_profile_);
		
		Debug.Log("PostProcessProfile : " + Resources.FindObjectsOfTypeAll(typeof(PostProcessProfile)).Length);
	}
	
}
